using System;

public partial class Pool {
    // Rendering stays at full quality and resolution in every tier. These checks
    // only guard the cadence policy and its interaction wake-up boundary.
    static void CheckFramePacing(){
        const double eps=1e-9;
        Assert(Math.Abs(FramePeriodFor(true,false,true,false,999)-1.0)<eps,"parked and minimized stay near 1 Hz");
        Assert(Math.Abs(FramePeriodFor(false,true,true,false,999)-CoveredTick)<eps,"covered windows do not paint");
        Assert(Math.Abs(FramePeriodFor(false,false,true,false,999)-1.0/60)<eps,"foreground window keeps full cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,true,true,999)-1.0/30)<eps,"mini keeps its active cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,0)-1.0/60)<eps,"just left foreground window stays smooth");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,IdleAfter-.01)-1.0/60)<eps,"no early idle throttle");
        foreach(double seconds in new[]{IdleAfter,30,3600,86400}){
            foreach(bool compact in new[]{false,true})
                Assert(Math.Abs(FramePeriodFor(false,false,false,compact,seconds)-1.0/30)<eps,"visible idle stays at 30 Hz");
        }
        Assert(Math.Abs(FramePeriodFor(false,false,false,true,0)-1.0/30)<eps,"wallpaper starts at its smooth cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,0)-1.0/60)<eps,"pointer restores active cadence");

        // A reused image must match a fresh render, even across strip boundaries,
        // clipped silhouettes, repeated clears and removal of the last fish.
        var reused=new FishRenderer(228,133,1,true);
        int[] actual=new int[228*133],expected=new int[actual.Length];
        foreach(int x in new[]{38,204,117,-100}){
            var fresh=new FishRenderer(228,133,1,true);
            reused.Clear();reused.Clear();
            foreach(var m in new[]{fresh,reused}){
                m.PickId=1;
                if(x>=0)m.QueueFish(0,x,x%133,0,1,1.3,0,0,.5,false,false);
            }
            fresh.Frame().CopyPixels(expected,228*4,0);
            reused.Frame().CopyPixels(actual,228*4,0);
            for(int i=0;i<actual.Length;i++)
                Assert(actual[i]==expected[i] && reused.OwnerAt(i%228,i/228)==fresh.OwnerAt(i%228,i/228),"no trailing pixels or stale hits");
        }
    }
}
