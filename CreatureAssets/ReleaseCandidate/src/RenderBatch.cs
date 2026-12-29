using System;
using System.Threading.Tasks;

internal sealed partial class FishRenderer {
    // Snapshot only numeric pose data. Workers never access WPF or game state.
    struct Pose {
        public sbyte owner;
        public int kind;
        public double x,y,z,size,yaw,pitch,roll,phase,stroke,bend,lid,joy,headSide,expression,signatureAge;
        public bool happy,eating,animal;
        public bool Transparent {get{return animal?kind==0:kind==52;}}
        public void Draw(FishRenderer target){
            target.PickId=owner;
            if(animal)target.Animal(kind,x,y,z,size,yaw,pitch,roll,phase,joy,headSide);
            else target.Fish(kind,x,y,z,size,yaw,pitch,roll,phase,happy,eating,stroke,bend,lid,expression,signatureAge);
        }
    }
    Pose[] batch;
    int batchSize;
    void Enqueue(Pose pose){
        if(batch==null)batch=new Pose[24];
        if(batchSize==batch.Length)Array.Resize(ref batch,batchSize*2);
        batch[batchSize++]=pose;
    }
    public void QueueFish(int kind,double x,double y,double z,double size,double yaw,double pitch,double roll,
            double phase,bool happy,bool eating,double stroke=.67,double bend=0,double lid=0,double expression=0,double signatureAge=-1){
        Enqueue(new Pose{owner=PickId,kind=kind,x=x,y=y,z=z,size=size,yaw=yaw,pitch=pitch,
            roll=roll,phase=phase,happy=happy,eating=eating,stroke=stroke,bend=bend,lid=lid,expression=expression,signatureAge=signatureAge});
    }
    public void QueueAnimal(int kind,double x,double y,double z,double size,double yaw,double pitch,double roll,
            double phase,double joy,double headSide=1){
        Enqueue(new Pose{animal=true,owner=PickId,kind=kind,x=x,y=y,z=z,size=size,yaw=yaw,pitch=pitch,
            roll=roll,phase=phase,joy=joy,headSide=headSide});
    }
    static readonly int maxWorkers=Math.Min(4,Math.Max(1,Environment.ProcessorCount/2));
    FishRenderer[] targets;
    int[] cuts;
    int[] touched;
    int used;
    void RenderRange(int part){
        var target=targets[part];
        for(int i=cuts[part];i<cuts[part+1];i++)batch[i].Draw(target);
    }
    void FlushBatch(){
        if(batchSize==0)return;
        int count=batchSize;
        // Blend translucent skirts and bells after merging opaque workers, far to near.
        for(int i=batchSize-1;i>=0;i--){
            Pose p=batch[i];
            if(!p.Transparent)continue;
            int j=i;
            while(j+1<batchSize && (!batch[j+1].Transparent || batch[j+1].z<p.z)){
                batch[j]=batch[j+1];j++;
            }
            batch[j]=p;count--;
        }
        int weight=count;
        for(int i=0;i<count;i++)if(batch[i].animal)weight++;
        int parts=Math.Min(maxWorkers,Math.Max(1,weight/4));
        if(parts==1){
            for(int i=0;i<count;i++)batch[i].Draw(this);
        }else{
            if(targets==null){
                targets=new FishRenderer[maxWorkers];targets[0]=this;
                cuts=new int[maxWorkers+1];
            }
            int pos=0,done=0;
            for(int n=1;n<=parts;n++){
                int goal=(weight*n+parts/2)/parts;
                while(done<goal)done+=batch[pos++].animal?2:1;
                cuts[n]=pos;
                if(targets[n-1]==null)targets[n-1]=new FishRenderer(w,h,density,owners!=null,true);
                targets[n-1].SetLighting(lightRig);
            }
            Parallel.For(0,parts,RenderRange);
            // Contiguous ranges merged in original order preserve depth ties
            // and the owner used for precise clicks on overlapping fish.
            for(int n=1;n<parts;n++)Merge(targets[n]);
        }
        for(int i=count;i<batchSize;i++)batch[i].Draw(this);
        batchSize=0;
    }
    void Merge(FishRenderer src){
        Triangles+=src.Triangles;src.Triangles=0;
        outlinePending|=src.outlinePending;
        for(int i=0;i<bands.Length;i++){
            bands[i].Union(src.bands[i]);src.bands[i]=new Band();
        }
        for(int i=0;i<src.used;i++){
            int j=src.touched[i];
            float depth=src.depths[j];src.depths[j]=0;
            if(depth<depths[j])continue;
            depths[j]=depth;pixels[j]=src.pixels[j];
            if(owners!=null)owners[j]=src.owners[j];
        }
        src.used=0;
    }
}
