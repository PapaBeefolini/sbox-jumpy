using Sandbox;

namespace Jumpy
{
	// The display frog on the main menu. Without a Frog component driving it, the anim graph
	// leaves it in its airborne pose, so this sits it down.
	public sealed class MenuFrog : Component
	{
		protected override void OnStart()
		{
			var renderer = GetComponent<SkinnedModelRenderer>();
			if ( !renderer.IsValid() )
				return;

			renderer.Animation.Parameters.Set( "Grounded", true );
		}
	}
}
