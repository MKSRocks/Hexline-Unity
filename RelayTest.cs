using System;
using MKS.Hexline;
public static class RelayTest
{
    static void Check(bool pass) { if(!pass) throw new Exception("Rule regression"); }
    public static void Main()
    {
        var b = new RelayBoard();
        Check(!b.Move(-1) && !b.Move(35) && !b.Move(6) && b.Turn == 0);
        Check(b.Move(1) && b.Move(2) && !b.Move(3) && b.Move(9));
        Check(!b.Move(9) && b.Turn == 3);
        b = new RelayBoard();
        while(!b.Won && !b.Lost)
        {
            int step = b.Hint();
            Console.Write(step + " ");
            Check(b.Move(step));
        }
        Check(b.Won && !b.Move(34) && b.Hint() == -1);
        Console.WriteLine("Win in " + b.Turn);
        b = new RelayBoard();
        for(int i=0; i<RelayBoard.Budget; i++) Check(b.Move(0));
        Check(b.Lost && !b.Move(1) && b.Hint() == -1);
    }
}
