using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Create a cart class that represents a shopping cart in an e-commerence app
//Cart should have the following instance fields: _cartId(string), _items(Dictionary of <string, double>)
//Cart should have the following methods: AddItem (add item to cart), RemoveItem (delete item from cart), GetTotal (sum of items in cart)
namespace ConsoleApp11
{
    public class Cart
    {
        //Fields 
        private string _cartId;
        private Dictionary<string, double>? _items;

        //Constructor Methods
        public Cart() {}

        public Cart(string cartId){
            _cartId = cartId;
            _items = new Dictionary<string, double>();
        }

        //Methods
        public void AddItem(string itemName, double price)
        {
            _items.Add(itemName, price);
        }
        public void RemoveItem(string itemName)
        {
            _items.Remove(itemName);
        }
        public double GetTotal()
        {
            double total = 0;
            foreach (KeyValuePair<string, double> item in _items)
            {
                total += item.Value;
            }
            return total;
        }

        //Override ToString Method
        public override string ToString()
        {
            string result = $"Cart Id: {_cartId}\n";
            foreach (KeyValuePair<string, double> item in _items)
            {
                result += $"{item.Key}:  ${item.Value.ToString()}\n";
            }
            result += $"Cart Total: $ {GetTotal().ToString()}\n";
            return result;
        }
        
    }
}