namespace MoreChemicalExpansions.core.machine
{
    public class RealTimeRecipeMachine : RecipeMachine
    {
        public bool onRun = false;
        protected RealTimeRecipeMachine(int baseQuality) : base(0, 1, baseQuality) { }
        protected override GameItem OnCreateItem(string id, string name, string description, string atlas, string sprite)
        {
            GameItem item = base.OnCreateItem(id, name, description, atlas, sprite);
            // 移除周期加工
            item.onCycleEndSlotItemFunc = null;
            // 注册实时加工
            item.onOneSecondItemFunc += OnTick;
            return item;
        }
        private void OnTick(GameItem item, GameInventory inventory, SlotMarker slot)
        {
            if (hMachineSkipNight.IsActive)
                return;

            preCheck();
            
            if (onRun)
                ProcessRecipes();
        }
        protected virtual void preCheck() { }
        protected void ProcessRecipes()
        {
            getInventory();

            foreach (MachineRecipe recipe in machineRecipe)
            {
                if (!recipe.matchRecipe(itemInventory))
                    continue;

                if (recipe.Process(this))
                    getInventory();
            }
        }
    }
}