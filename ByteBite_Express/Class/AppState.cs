public static class AppState {
    public static int ActiveUserId { get; set; } = 0;
    public static string ActiveUserEmail { get; set; } = string.Empty;
    public static bool IsLoggedIn => ActiveUserId > 0;
    private static double _taxtRateValue = 0.08;
    private static int _selectedCategoryValue = 1;
    private static int _selectedManagerNavValue = 1;
    private static int _selectedItem = 0;
    private static List<int[]> _cartItems = new();
    public static event Action? SelectedCategoryChanged;
    public static event Action? SelectedManagerNavChanged;
    public static event Action? SelectedItemChanged;
    public static event Action? CartChanged;

    public static double TaxRateValue {
        get => _taxtRateValue;
        set {
            if (_taxtRateValue == value) return;
            _taxtRateValue = value;
        }
    }

    // Category Selection Management ----------------------------------------------------------------------
    public static int SelectedCategoryValue {
        get => _selectedCategoryValue;
        set {
            if (_selectedCategoryValue == value) return;
            _selectedCategoryValue = value;
            SelectedCategoryChanged?.Invoke();
        }
    }
    // Manager Navigation Selection Management ----------------------------------------------------------------------
    public static int SelectedManagerNavValue {
        get => _selectedManagerNavValue;
        set {
            if (_selectedManagerNavValue == value) return;
            _selectedManagerNavValue = value;
            SelectedManagerNavChanged?.Invoke();
        }
    }
    // Item Selection Management ----------------------------------------------------------------------
    private static int SelectedItem {
        get => _selectedItem;
        set {
            if (_selectedItem == value) return;
            _selectedItem = value;
            SelectedItemChanged?.Invoke();
        }
    }
    public static void SetSelectedItem(int itemId) {
        SelectedItem = itemId;
    }
    public static void ClearSelectedItem() {
        SelectedItem = 0;
    }
    public static bool IsItemSelected(int itemId) {
        return  _selectedItem == itemId;
    }
    public static bool IsSameSelection(int itemId) {
        return SelectedItem == itemId;
    }
    public static int getSelectedItem() {
        return SelectedItem;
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