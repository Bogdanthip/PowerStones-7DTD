public interface IItemStackController
{
	ItemStack ItemStack { get; set; }

	bool IsSelected { get; set; }

	int SlotNumber { get; }

	ItemStackGrid Source { get; }

	XUiC_ItemStack.StackLocationTypes StackLocation { get; }

	XUiC_ItemInfoWindow InfoWindow { get; set; }

	XUiWindowGroup WindowGroup { get; }

	XUi xui { get; }

	XUiController Controller { get; }

	void ForceRefreshItemStack();

	void HandleMoveToPreferredLocation();
}
