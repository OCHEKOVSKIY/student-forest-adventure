using System;
using System.Linq;
using System.Collections.Generic;
class Route {
 static RunSave run;
 static Battle b=>run.Game;
 static void Cmd(int c){
  if(!run.Send(c))throw new Exception("Rejected "+c+" in "+b.Zone+" at "+b.Hero);
 }
 static void Play(params int[] codes){
  foreach(int c in codes)Cmd(c);
  Cmd(81);
  while(b.Tick!=0) {
   Cmd(82);
   run.Write("route.save");
   run=RunSave.Read("route.save");
  }
 }
 static void Walk(int goal){
  int zone=b.Zone;
  for(int k=0;k<15 && b.Hero!=goal && b.Zone==zone && !b.End;k++){
   var q=new Queue<int>(); q.Enqueue(goal);
   var next=new Dictionary<int,int>(); next[goal]=-1;
   while(q.Count>0){
    int p=q.Dequeue();
    foreach(int n in GridMap.Around(p))
     if((n!=33||n==b.Hero)&&!next.ContainsKey(n)&&!b.Room.Blocked(n)&&b.Room.At(n)==null&&b.Room.Tile(n)!='~'){
      next[n]=p;q.Enqueue(n);
     }
   }
   int t=b.Hero;
   while(b.Plan.Actions.Count<3 && t!=goal){
    t=next[t]; Cmd(t);
   }
   Play();
  }
  Console.WriteLine($"{zone} -> {goal}: {b.Zone} pos{b.Hero} hp{b.Hp.Current} time{b.Seconds} quests{b.Score}");
 }
 static void Main(){
  run=new RunSave(1);
  Walk(12);Walk(43);
  Walk(22);Walk(33);Walk(42);Walk(43);
  if(run.Send(40) || b.Plan.EnergyUsed!=0) throw new Exception("distant attack");
  Walk(38);
  if(run.Send(40)) throw new Exception("attack before step");
  Cmd(39); Cmd(40); Cmd(80); Cmd(80);
  if(run.Send(40)) throw new Exception("undo bypass");
  Play(39,40);Play(40);Walk(43);Walk(43);
  Walk(12);Walk(43);
  Walk(15);Walk(43);
  Walk(43);
  Walk(12);Walk(16);Walk(43);
  Walk(18);Walk(43);
  if(b.Lunch)Play(83);
  Walk(38);
  for(int i=0;i<9 && !b.End && b.Room.Actors[0].Hp.IsAlive;i++){
   if(b.Needs.EmbarrassmentPending)Play(38,39);
   else if(b.Hero==38)Play(77,77,39); else Play(40,38,39);
  }
  Walk(43);
  if(!b.Won||b.Score!=3)throw new Exception("no win");
 }
}
