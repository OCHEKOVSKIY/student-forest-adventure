using System;
class Checks {
 static void Main(){
  var b=new Battle(5);
  for(int i=0;i<60;i++){
   b.Input(81);
   while(b.Tick>0) b.Input(82);
  }
  if(!b.End || b.Won || b.Seconds!=0 || b.Input(81))throw new Exception("timeout");
  var game=new Battle(1);
  game.Input(79);
  game.Input(81);
  game.Input(82);
  if(game.Cup) throw new Exception("cup");
  game.Input(82);game.Input(82);
  if(game.Plan.EnergyLimit!=5)throw new Exception("boost");
  foreach(var h in game.Map){
   if(h.Layout.Length!=77||h.Layout[43]!='E')throw new Exception(h.Name);
   foreach(var e in h.Actors)if(h.Blocked(e.Cell))throw new Exception(h.Name+e.Name);
  }
  Console.WriteLine("Timeout, coffee, map passed");
 }
}
