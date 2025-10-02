using RimWorld;
using Verse;

namespace YourName.ShuttleLoader
{
    public static class ShuttleTargeter
    {
        public static void BeginSelectAndQueue(Thing _shuttle)
        {
            if (_shuttle == null || !_shuttle.Spawned) return;
            CompTransporter ct = _shuttle?.TryGetComp<CompTransporter>();
            TargetingParameters parms = TargetingParameters.ForThing();


            Find.Targeter.BeginTargeting(
            parms,
            target =>
            {
                var th = target.Thing;
                if (th == null) return;

                var tr = new TransferableOneWay();
                tr.things.Add(th);
                ct.AddToTheToLoadList(tr, 1);

                Find.Targeter.StopTargeting();
                Messages.Message($"Queued hauling {th.LabelNoCount} into shuttle.", th, MessageTypeDefOf.TaskCompletion);
            },
            null,
            null
            );
        }
    }
}