public static class AppState {
    private static double _taxtRateValue = 0.08;
    private static int _selectedCategoryValue = 1;
    private static int _selectedManagerNavValue = 1;
    private static int[] _selectedItem = new[] { 0, 0 };
    private static List<int[]> _cartItems = new();
    public static event Action? SelectedCategoryChanged;
    public static event Action? SelectedManagerNavChanged;
    public static event Action? SelectedItemChanged;
    public static event Action? CartChanged;

    public static double TaxRateValue
    {
        get => _taxtRateValue;
        set {
            if (_taxtRateValue == value) return;
            _taxtRateValue = value;
        }
    }

    // Category Selection Management ----------------------------------------------------------------------
    public static int SelectedCategoryValue
    {
        get => _selectedCategoryValue;
        set
        {
            if (_selectedCategoryValue == value) return;
            _selectedCategoryValue = value;
            SelectedCategoryChanged?.Invoke();
        }
    }
    // Manager Navigation Selection Management ----------------------------------------------------------------------
    public static int SelectedManagerNavValue
    {
        get => _selectedManagerNavValue;
        set
        {
            if (_selectedManagerNavValue == value) return;
            _selectedManagerNavValue = value;
            SelectedManagerNavChanged?.Invoke();
        }
    }
    // Item Selection Management ----------------------------------------------------------------------
    public static int[] SelectedItem
    {
        get => _selectedItem;
        set
        {
            int categoryId = (value != null && value.Length > 0) ? value[0] : 0;
            int itemId = (value != null && value.Length > 1) ? value[1] : 0;

            var next = (categoryId > 0 && itemId > 0)
                ? new[] { categoryId, itemId }
                : new[] { 0, 0 };

            if (_selectedItem.SequenceEqual(next)) return;
            _selectedItem = next;
            SelectedItemChanged?.Invoke();
        }
    }
    public static void SetSelectedItem(int categoryId, int itemId) {
        SelectedItem = (categoryId > 0 && itemId > 0)
            ? new[] { categoryId, itemId }
            : new[] { 0, 0 };
    }
    public static void SetSelectedItem(int itemId) {
        SetSelectedItem(_selectedCategoryValue, itemId);
    }
    public static void ClearSelectedItem() {
        SelectedItem = new[] { 0, 0 };
    }
    public static bool IsItemSelected(int categoryId, int itemId) {
        return _selectedItem.Length >= 2 &&
               _selectedItem[0] == categoryId &&
               _selectedItem[1] == itemId;
    }
    public static bool IsSameSelection(int categoryId, int itemId) {
        return SelectedItem.Length >= 2 &&
               SelectedItem[0] == categoryId &&
               SelectedItem[1] == itemId;
    }

    // Cart Management ----------------------------------------------------------------------
    public static int[][] CartItems => _cartItems.Select(entry => new[] { entry[0], entry[1] }).ToArray();

    public static void AddToCart(int itemId, int quantityToAdd = 1) {
        if (itemId <= 0 || quantityToAdd <= 0) return;
        var existing = _cartItems.FirstOrDefault(entry => entry[0] == itemId);
        if (existing != null) {
            existing[1] += quantityToAdd;
        }
        else {
            _cartItems.Add(new[] { itemId, quantityToAdd });
        }
        CartChanged?.Invoke();
    }
    public static void DecreaseItemQuantity(int itemId, int quantityToDecrease = 1) {
        //if (itemId <= 0 || quantityToDecrease <= 0) return;
        //var existing = _cartItems.FirstOrDefault(entry => entry[0] == itemId);
        //if (existing != null) {
        //    existing[1] -= quantityToDecrease;
        //}
        //else {return;}

        if (itemId <= 0 || quantityToDecrease <= 0) return;
        var existing = _cartItems.FirstOrDefault(entry => entry[0] == itemId);
        if (existing == null) return;
        SetCartQuantity(itemId, existing[1] - quantityToDecrease);
        //CartChanged?.Invoke();
    }
    public static void SetCartQuantity(int itemId, int quantity) {
        var existing = _cartItems.FirstOrDefault(entry => entry[0] == itemId);
        if (existing == null) return;
        if (quantity <= 0) {
            _cartItems.Remove(existing);
        }
        else {
            existing[1] = quantity;
        }
        CartChanged?.Invoke();
    }
    public static void RemoveFromCart(int itemId) {
        int removed = _cartItems.RemoveAll(entry => entry[0] == itemId);
        if (removed > 0) {
            CartChanged?.Invoke();
        }
    }
    public static void ClearCart() {
        if (_cartItems.Count == 0) return;
        _cartItems.Clear();
        CartChanged?.Invoke();
    }
}