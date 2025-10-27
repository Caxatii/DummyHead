using System;

namespace Domain
{
	[Serializable]
    public struct PunchData
    {
		public float Force;

		public PunchData(float force)
		{
			Force = force;
		}
    }
}