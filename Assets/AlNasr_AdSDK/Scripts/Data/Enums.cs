
namespace AlNasrReactors.Data
{
	internal enum Orientation
	{
		Portrait  = 0,
		Landscape = 1
	}//enum end

	public enum BannerColor
	{
		White = 0,
		Black = 1
	}//enum end

	public enum RewardedPlacement
	{
		ExtraCoin    = 0,
		Claim        = 1,
		UnlockItem   = 2,
		UnlockLevel  = 3,
		SkipLevel    = 4,
		// Add your extra placements here
	}//enum end

	public enum InterPlacement
	{
		LevelComplete   = 0,
		LevelFail       = 1,
		SelectionScreen = 2,
		BackButton      = 3,
		HomeButton      = 4,
		PauseButton     = 5,
		// Add your extra placements here
	}//enum end

	public enum IAPType
	{
		ConsumeAble=0,
		NonConsumable=1,
		subscription=2
	}//enum end

}//namespace end