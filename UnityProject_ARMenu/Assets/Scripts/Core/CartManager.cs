using System;
using System.Collections.Generic;
using UnityEngine;
using ARMenu.Data;

namespace ARMenu.Core
{
    [System.Serializable]
    public class CartItem
    {
        public MenuItemData itemData;
        public int quantity;

        public double GetTotalPrice()
        {
            return itemData.price * quantity;
        }
    }

    public class CartManager : MonoBehaviour
    {
        public static CartManager Instance { get; private set; }

        public event Action OnCartChanged;

        [SerializeField] private List<CartItem> cartItems = new List<CartItem>();
        public List<CartItem> Items => cartItems;

        [Header("Taxes & Service Fees")]
        public float taxRatePercent = 10f;       // Pajak PB1 Restoran 10%
        public float serviceFeePercent = 5f;     // Service charge 5%

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddItem(MenuItemData data, int quantity = 1)
        {
            if (data == null || quantity <= 0) return;

            CartItem existing = cartItems.Find(x => x.itemData.id == data.id);
            if (existing != null)
            {
                existing.quantity += quantity;
            }
            else
            {
                cartItems.Add(new CartItem { itemData = data, quantity = quantity });
            }

            OnCartChanged?.Invoke();
        }

        public void ReduceItem(string menuId)
        {
            CartItem existing = cartItems.Find(x => x.itemData.id == menuId);
            if (existing != null)
            {
                existing.quantity -= 1;
                if (existing.quantity <= 0)
                {
                    cartItems.Remove(existing);
                }
                OnCartChanged?.Invoke();
            }
        }

        public void RemoveItem(string menuId)
        {
            int removed = cartItems.RemoveAll(x => x.itemData.id == menuId);
            if (removed > 0)
            {
                OnCartChanged?.Invoke();
            }
        }

        public void ClearCart()
        {
            cartItems.Clear();
            OnCartChanged?.Invoke();
        }

        public int GetTotalItemCount()
        {
            int count = 0;
            foreach (var item in cartItems) count += item.quantity;
            return count;
        }

        public double CalculateSubtotal()
        {
            double subtotal = 0;
            foreach (var item in cartItems) subtotal += item.GetTotalPrice();
            return subtotal;
        }

        public double CalculateTax()
        {
            return CalculateSubtotal() * (taxRatePercent / 100.0);
        }

        public double CalculateServiceFee()
        {
            return CalculateSubtotal() * (serviceFeePercent / 100.0);
        }

        public double CalculateGrandTotal()
        {
            return CalculateSubtotal() + CalculateTax() + CalculateServiceFee();
        }

        public string GetFormattedCurrency(double amount)
        {
            return string.Format(new System.Globalization.CultureInfo("id-ID"), "Rp {0:N0}", amount);
        }

        public string GenerateReceiptText()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("         AR RESTAURANT MENU RECEIPT      ");
            sb.AppendLine("          Simulasi Pesanan Digital       ");
            sb.AppendLine("========================================");
            sb.AppendLine($"Waktu: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine("----------------------------------------");

            foreach (var item in cartItems)
            {
                sb.AppendLine($"{item.itemData.menuName}");
                sb.AppendLine($"  {item.quantity}x @ {GetFormattedCurrency(item.itemData.price)} = {GetFormattedCurrency(item.GetTotalPrice())}");
            }

            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"Subtotal      : {GetFormattedCurrency(CalculateSubtotal())}");
            sb.AppendLine($"Pajak PB1 (10%): {GetFormattedCurrency(CalculateTax())}");
            sb.AppendLine($"Service (5%)  : {GetFormattedCurrency(CalculateServiceFee())}");
            sb.AppendLine("========================================");
            sb.AppendLine($"TOTAL TAGIHAN : {GetFormattedCurrency(CalculateGrandTotal())}");
            sb.AppendLine("========================================");
            sb.AppendLine("Terima kasih telah menggunakan AR Menu!");
            return sb.ToString();
        }
    }
}
