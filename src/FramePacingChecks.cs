using System;

public partial class Pool {
    // Rendering stays at full quality and resolution in every tier. These checks
    // only guard the cadence policy and its interaction wake-up boundary.
    static void CheckFramePacing(){
        const double eps=1e-9;
        Assert(Math.Abs(FramePeriodFor(true,false,true,false,999)-1.0)<eps,"parked and minimized stay near 1 Hz");
        Assert(Math.Abs(FramePeriodFor(false,true,true,false,999)-CoveredTick)<eps,"covered windows do not paint");
        Assert(Math.Abs(FramePeriodFor(false,false,true,false,999)-1.0/60)<eps,"foreground window keeps full cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,true,true,999)-1.0/30)<eps,"quiet and mini keep their active cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,0)-1.0/60)<eps,"just left foreground window stays smooth");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,IdleAfter-.01)-1.0/60)<eps,"no early idle throttle");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,IdleAfter+.01)-1.0/IdleFrameRate)<eps,"visible background slows after leaving");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,DeepIdleAfter+.01)-1.0/DeepIdleFrameRate)<eps,"long idle reaches deep cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,true,0)-1.0/30)<eps,"wallpaper starts at its smooth cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,true,DeepIdleAfter+.01)-1.0/DeepIdleFrameRate)<eps,"deep idle overrides wallpaper cadence");
        Assert(Math.Abs(FramePeriodFor(false,false,false,false,DeepIdleAfter+.01)-FramePeriodFor(false,false,false,true,DeepIdleAfter+.01))<eps,"deep cadence is shared by visible background modes");
    }
}
