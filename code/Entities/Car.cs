using Sandbox;
using System.Collections.Generic;

namespace Jumpy
{
	public class Car : MovingEntity
	{
		private static readonly string[] models =
		{
			"models/car-lowpoly-1.vmdl",
			"models/car-lowpoly-2.vmdl",
			"models/car-lowpoly-3.vmdl",
			"models/car-lowpoly-4.vmdl",
			"models/car-lowpoly-5.vmdl",
			"models/car-lowpoly-6.vmdl",
		};

		// AnimGraph 2 graph for each model, grouped by wheelbase (the rigs differ in wheel positions).
		private static readonly Dictionary<string, string> graphs = new()
		{
			["models/car-lowpoly-1.vmdl"] = "animgraphs/car_small.ag",
			["models/car-lowpoly-2.vmdl"] = "animgraphs/car_long.ag",
			["models/car-lowpoly-3.vmdl"] = "animgraphs/car_small.ag",
			["models/car-lowpoly-4.vmdl"] = "animgraphs/car_mid.ag",
			["models/car-lowpoly-5.vmdl"] = "animgraphs/car_mid.ag",
			["models/car-lowpoly-6.vmdl"] = "animgraphs/car_mid.ag",
		};

		private static readonly Color[] colors =
		{
			new Color( 0.6f, 0.05f, 0.05f ),
			new Color( 0.05f, 0.6f, 0.05f ),
			new Color( 0.05f, 0.05f, 0.6f ),
			new Color( 0.6f, 0.05f, 0.6f ),
			new Color( 0.6f, 0.6f, 0.6f ),
			new Color( 0.05f, 0.6f, 0.6f ),
			new Color( 0.6f, 0.6f, 0.05f ),
		};

		protected override void OnStart()
		{
			SetAppearance( Game.Random.FromArray( models ), Game.Random.FromArray( colors ) );
		}

		[Rpc.Broadcast( NetFlags.OwnerOnly )]
		private void SetAppearance( string modelPath, Color color )
		{
			ModelRenderer renderer = Components.Get<ModelRenderer>();
			ModelCollider modelCollider = Components.Get<ModelCollider>();
			if ( !renderer.IsValid() || !modelCollider.IsValid() )
				return;

			renderer.Model = Model.Load( modelPath );
			renderer.Tint = color;

			if ( renderer is SkinnedModelRenderer skinned && graphs.TryGetValue( modelPath, out string graphPath ) )
				skinned.Animation.Graph = Sandbox.Animation.Graph.Load( graphPath );

			modelCollider.Model = renderer.Model;
		}
	}
}
