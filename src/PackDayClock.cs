#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Cache;
using System.Threading;

// The reward calendar is a fixed UTC+8 day. Only a fresh HTTPS response
// opens a day. Elapsed process time can close it but never open the next one.
// No wall-clock value, time zone, stored date or update timestamp is a fallback.
internal sealed class PackDayClock
{
    const string Project="/miniongk/PawCursor";
    const int TimeoutMs=4000;
    static readonly int[] Delays={10000,30000,60000,120000,300000};
    readonly Stopwatch clock;
    readonly bool preferGitee;
    DateTime start;
    long since=-1,retryAt;
    int failures;
    bool busy;
    sealed class Sample {internal DateTime Utc;internal long Tick;}
    Sample completed;

    internal PackDayClock(Stopwatch host,bool gitee){clock=host;preferGitee=gitee;}
    internal bool Offline {get{return failures>0&&!busy;}}
    // Reject cached pages, redirects, ambiguous dates and late replies.
    internal static bool Parse(int status,string header,string age,long rtt,out DateTime utc){
        utc=default(DateTime);
        return status==200&&(string.IsNullOrEmpty(age)||age=="0")&&rtt>=0&&rtt<=TimeoutMs
            &&DateTime.TryParseExact(header,"r",CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal|DateTimeStyles.AdjustToUniversal,out utc)
            &&utc.Year>=2026&&utc.Year<9999;
    }
    internal static DateTime Fetch(bool gitee){
        try{
            // One HEAD to an existing project host. The nonce is new for
            // each request and does not identify the installation or album.
            string host=gitee?"gitee.com":"github.com";
            var uri=new Uri("https://"+host+Project+"?clock="+Guid.NewGuid().ToString("N"));
#if PAW_PORTABLE
            using var client=new System.Net.Http.HttpClient(new System.Net.Http.HttpClientHandler{
                AllowAutoRedirect=false,UseCookies=false
            }){Timeout=TimeSpan.FromMilliseconds(TimeoutMs)};
            using var request=new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Head,uri);
            request.Headers.UserAgent.ParseAdd("PawCursor/Studio");
            request.Headers.CacheControl=new System.Net.Http.Headers.CacheControlHeaderValue{NoCache=true,NoStore=true};
            var elapsed=Stopwatch.StartNew();
            using var reply=client.Send(request,System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
            string Header(string key)=>reply.Headers.TryGetValues(key,out var v)?string.Join(",",v):null;
            if(reply.RequestMessage?.RequestUri==uri&&Parse((int)reply.StatusCode,Header("Date"),
                Header("Age"),elapsed.ElapsedMilliseconds,out DateTime utc))return utc;
        }catch(System.Net.Http.HttpRequestException){}catch(OperationCanceledException){}
#else
            if((int)ServicePointManager.SecurityProtocol!=0&&((int)ServicePointManager.SecurityProtocol&3072)==0)
                ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
            var req=(HttpWebRequest)WebRequest.Create(uri);
            req.Method="HEAD";req.AllowAutoRedirect=false;req.KeepAlive=false;
            req.Timeout=req.ReadWriteTimeout=TimeoutMs;
            req.UserAgent="PawCursor/Studio";
            req.CachePolicy=new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
            req.Headers[HttpRequestHeader.CacheControl]="no-cache, no-store";
            var elapsed=Stopwatch.StartNew();
            using(var reply=(HttpWebResponse)req.GetResponse()){
                DateTime utc;
                if(reply.ResponseUri==uri&&Parse((int)reply.StatusCode,reply.Headers["Date"],
                    reply.Headers["Age"],elapsed.ElapsedMilliseconds,out utc))return utc;
            }
        }catch(WebException ex){if(ex.Response!=null)ex.Response.Close();}
#endif
        catch(InvalidOperationException){}catch(NotSupportedException){}
        catch(System.IO.IOException){}catch(System.Security.SecurityException){}
        return default(DateTime);
    }
    void Read(object ignored){
        var result=new Sample();
        try{
            result.Utc=Fetch(preferGitee);
            if(result.Utc==default(DateTime))result.Utc=Fetch(!preferGitee);
        }catch(Exception ex){
            // A broken system proxy or network configuration should never
            // terminate the desktop companion from a background thread.
            if(ex is OutOfMemoryException||ex is ThreadAbortException)throw;
        }finally{
            result.Tick=clock.ElapsedMilliseconds;
            Interlocked.Exchange(ref completed,result);
        }
    }
    internal DateTime? At(long tick){
        if(since<0||tick<since||tick-since>=86400000)return null;
        DateTime now=start.AddMilliseconds(tick-since);
        return now.Date==start.Date?(DateTime?)now:null;
    }
    internal void Accept(DateTime utc,long tick){
        if(utc.Kind!=DateTimeKind.Utc||utc.Year<2026||utc.Year>=9999||tick<0){
            retryAt=tick+Delays[Math.Min(failures,Delays.Length-1)];
            failures=Math.Min(Delays.Length,failures+1);
            return;
        }
        start=DateTime.SpecifyKind(utc.AddHours(8),DateTimeKind.Unspecified);
        since=tick;failures=0;retryAt=0;
    }
    internal DateTime? Poll(long tick,bool active,bool retry){
        var result=Interlocked.Exchange(ref completed,null);
        if(result!=null){
            busy=false;
            Accept(result.Utc,result.Tick);
            if(tick<result.Tick)return null;
        }
        DateTime? now=At(tick);
        if(!now.HasValue&&!busy&&active&&(tick>=retryAt||retry)){
            busy=ThreadPool.QueueUserWorkItem(Read);
            if(!busy)Accept(default(DateTime),tick);
        }
        return now;
    }
}
#endif
