using System;
class Tests
{
    static void Check(bool ok,string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
    static void Main()
    {
        var f=new ClickFilter();
        Check(!f.Block(true,1,0,0) && !f.Block(false,10,0,0),"first click");
        Check(f.Block(true,109,4,-4),"99 ms");
        f.Enabled=false;
        Check(f.Block(false,109,4,-4),"release after pause");
        f.Enabled=true;
        Check(!f.Block(true,110,0,0),"100 ms boundary");
        f.Block(false,120,0,0);
        Check(!f.Block(true,125,5,0),"movement");
        f.Block(false,130,0,0);
        f.Enabled=false;
        Check(!f.Block(true,131,0,0),"pause");
        f.Enabled=true;
        f.Delay=40;
        f.Block(false,uint.MaxValue-10,0,0);
        Check(f.Block(true,5,0,0) && f.Block(false,6,0,0),"clock rollover");
        Check(!f.Block(true,30,0,0) && f.Blocked==2,"custom delay and count");
    }
}
