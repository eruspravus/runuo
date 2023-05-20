using System;
using System.Collections;
using Server.Targeting;
using Server.Network;



namespace Server.Mobiles
{
    public interface IAnimatedNPC
    {
        int AnimationAction { get; set; }
		int AnimationDelayMin { get; set; }
		int AnimationDelayMax { get; set;}
		DateTime NextAnimation { get; set; }
    }
}