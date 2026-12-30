#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Replace the gait in local space before solving the head, garment,
    // shadow and limb contacts. Leave heading, camera and cursor tracking
    // alone. The original paws still take a tap, wash or stretch.
    void CubGlide()
    {
        if(!CardMyths.Floats(myth))return;
        bool flipper=myth==CardMyths.KunPeng||myth==CardMyths.Merling||myth==CardMyths.CloudWhale;
        bool pond=myth==CardMyths.Kappa||myth==CardMyths.Tortoise;
        bool feather=myth==CardMyths.Phoenix||myth==CardMyths.SunCrow||myth==CardMyths.Crane;
        bool drake=myth==CardMyths.Dragon||myth==CardMyths.Pegasus||myth==CardMyths.Griffin||myth==CardMyths.Ember;
        bool sprite=myth==CardMyths.Blossom||myth==CardMyths.Moonlet||myth==CardMyths.Genie;
        bool treasure=myth==CardMyths.Mimic,lantern=myth==CardMyths.Firefly;

        double t=cubTime,move=Ease.Smooth(cubSwim);
        double free=1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
        double swim=move*free;
        double wave=Math.Sin(t*3.18),power=Math.Sin(t*5.37),wake=Math.Cos(t*5.37);
        bool hover=flipper||myth==CardMyths.Tortoise||myth==CardMyths.Dragon||sprite||lantern||treasure;
        double active=hover?1:move;
        if(active<=0)return;
        // A high leap already carries its own elevation. Do not stack a
        // second rise on it. The original sleeping coil can drift quietly.
        double height=hover?8.24+3.22*wave*cubWake:0;
        if(sprite)height=myth==CardMyths.Genie?1.51:6.64+2.73*wave*cubWake;
        if(treasure)height=4.72+1.77*wave*cubWake;
        if(CardState=="walk"||CardState=="run"){
            // Slow and fast travel share one continuous phase. This removes
            // the contact bounce of the stock bird, frog and fox skeletons.
            p.offset.y=Ease.Mix(p.offset.y,0,swim);
        }
        double rise=feather?15.34+3.51*Math.Sin(t*8.37+2.21):
            pond?15.31+3.53*wave:flipper?14.71+3.26*wave:
            drake?14.65+3.32*Math.Sin(t*5.81):sprite?11.21+3.16*wave:
            lantern?17.92+3.32*wave:5.36+2.48*wave;
        height=Ease.Mix(height,rise,swim);
        // Hand over from hovering to the jump slowly enough that the
        // rising body never reverses direction during the first wingbeat.
        double top=CardState=="pounce"?Math.Max(19,1.6+1.8*height):19;
        p.offset.y+=height*(1-Ease.Ramp(p.offset.y,1.6,top));
        // Neither a fish's tail nor the base of a lamp has two heel
        // contacts. Keep their unused anchors inside the body at rest.
        if(flipper||treasure||myth==CardMyths.Genie||lantern){
            p.bl=p.hips+new V(5,0,-3);p.br=p.hips+new V(-5,0,-3);
        }
        if(swim<=0)return;
        p.hipTilt*=1-swim;p.chestTilt*=1-swim;
        p.ground*=1-swim;
        p.scale=Ease.Mix(p.scale,1,swim);
        p.roll=Ease.Mix(p.roll,.054*wave,swim);
        p.pitch=Ease.Mix(p.pitch,.037*power,swim);
        p.look.z=Ease.Mix(p.look.z,.048*wave,.66*swim);
        V rear,front,skull,palm,ankle;
        if(flipper){
            bool pearl=myth==CardMyths.Merling;
            rear=new V(-2.91*power,pearl?27:33,-13.23);
            front=new V(1.27*power,pearl?39:34.71,6.42);
            skull=new V(2.63*wake,pearl?54.31:36.34,pearl?16.22:23.12);
            palm=front+new V(26.71+3.51*power,-4.61+6.39*wake,-1.86+8.91*power);
            ankle=rear+new V(6.6,-3,-7.43);
            p.look.y-=swim*.087;
        }else if(pond){
            bool frog=myth==CardMyths.Kappa;
            rear=new V(1.11*power,frog?26.41:17.47,-11.32);
            front=new V(-1.21*power,frog?35.16:19.16,10.23);
            skull=new V(-1.68*wake,frog?50.13:25.37,frog?20.54:25.62);
            palm=front+new V(27.76+7.61*wake,-4.31+3.44*wake,-1.17+13.71*power);
            ankle=rear+new V((frog?10.67:17.46)+4.39*power,-4.97+3.21*power,-13.88+6.19*wake);
            if(frog)p.pitch+=.32*swim;
        }else if(feather){
            double flap=Math.Sin(t*8.37);
            rear=new V(0,22.67,-11.51);
            front=new V(0,30.11,6.19);
            skull=new V(0,42.92-1.72*flap,23.61);
            palm=V.Mix(front,rear,.25)+new V(38.14-5.92*flap*flap,
                19.81*flap,-4.39-4.16*flap);
            ankle=rear+new V(7.41,-12.14+1.14*flap,-9.22);
            p.cradle.z=Ease.Mix(p.cradle.z,1,swim);
            p.look.y-=.11*swim;
        }else if(drake){
            bool sea=myth==CardMyths.Dragon;
            rear=new V(sea?-4.13*power:0,28.41+2.62*power,-15.54);
            front=new V(sea?1.77*power:0,31.11+1.67*wake,11.81);
            skull=new V(sea?3.71*wake:0,49.86-2.71*power,25.51);
            palm=front+new V(sea?15.11:10.46,-16.77+2.77*wake,sea?6.73*power:10.31);
            ankle=rear+new V(10.61,-15.62+1.63*power,-12.73);
        }else if(sprite){
            bool wish=myth==CardMyths.Genie;
            double baseY=wish?24.36:0;
            rear=new V(.26*power,13.61+baseY,-6.68);
            front=new V(-.79*power,21.22+baseY,5.53);
            skull=new V(-.96*power,(wish?75.84:41.74)+1.62*wake,14.79);
            palm=front+new V(16.16,-3.16+4.21*power,5.83);
            ankle=rear+new V(5.89,-4.84+1.71*power,-1.97);
            p.cradle.z=Ease.Mix(p.cradle.z,1,swim);
        }else if(lantern){
            rear=new V(0,13.21,0);
            front=new V(6.14*power,17.31+2.81*wake,14.71);
            skull=new V(7.55*wake,26.38+2.34*power,29.04);
            palm=front+new V(6.19,0,0);ankle=rear+new V(5,0,0);
            p.cradle=V.Mix(p.cradle,new V(power,wake,1),swim);
        }else{
            rear=new V(0,22.83,-6.72);
            front=new V(0,31.56,4.42);
            skull=new V(0,44.29,8.32);
            palm=front+new V(22.61,2.16+6.91*power,-4.21);ankle=rear+new V(6,0,0);
        }
        p.hips=V.Mix(p.hips,rear,swim);
        p.chest=V.Mix(p.chest,front,swim);
        p.head=V.Mix(p.head,skull,swim);
        p.fl=V.Mix(p.fl,palm,swim);
        p.fr=V.Mix(p.fr,new V(-palm.x,palm.y,palm.z),swim);
        p.bl=V.Mix(p.bl,ankle,swim);
        p.br=V.Mix(p.br,new V(-ankle.x,ankle.y,ankle.z),swim);
    }
}
#endif
