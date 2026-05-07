using HomeControl.Finances.Domain.Entity.PurchaseAggregate;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace HomeControl.Finances.UnitTest.Domain.Entity.PurchaseAggregate
{
    [TestClass]
    public class PurchaseTest
    {

        [TestMethod]
        public void Purchase_Constructor_Parameterless_AssertEmptyValues()
        {
            Purchase p = new();
            Assert.AreEqual(0, p.Id);
            Assert.AreEqual(DateTime.MinValue, p.Date);
            Assert.AreEqual(0, p.TotalValue);
            Assert.IsNull(p.Obs);

            Assert.IsNull(p.AccountId);
            Assert.IsNull(p.StoreId);
            Assert.IsNull(p.CardId);
            Assert.IsNull(p.Installments);

            Assert.IsNotNull(p.Itens);
            Assert.IsEmpty(p.Itens);
        }

        [TestMethod]
        public void Purchase_AddItem_Assert_TotalValue_ItemCount()
        {
            Purchase p = new();

            p.AddItem(new PurchaseItem(100, 2));
            Assert.AreEqual(200, p.TotalValue);
            Assert.HasCount(1, p.Itens);

            p.AddItem(new PurchaseItem(50, 2));
            Assert.AreEqual(300, p.TotalValue);
            Assert.HasCount(2, p.Itens);
        }

        [TestMethod]
        public void Purchase_UpdateItem_Assert_TotalValue_ItemCount()
        {
            Purchase p = new();

            p.AddItem(new PurchaseItem(10, 1));
            p.AddItem(new PurchaseItem(20, 2));
            Assert.AreEqual(50, p.TotalValue);
            Assert.HasCount(2, p.Itens);

            p.UpdateItem(0, new PurchaseItem(50, 4));
            Assert.AreEqual(240, p.TotalValue);
            Assert.HasCount(2, p.Itens);

            Assert.AreEqual(50, p.Itens.ElementAt(0).UnitValue);  //Verifica se o item continua na mesma posição
            Assert.AreEqual(4, p.Itens.ElementAt(0).Quantity);      //Verifica se o item continua na mesma posição

            p.UpdateItem(1, new PurchaseItem(30, 5));
            Assert.AreEqual(350, p.TotalValue);
            Assert.HasCount(2, p.Itens);

            Assert.AreEqual(30, p.Itens.ElementAt(1).UnitValue);    //Verifica se o item continua na mesma posição
            Assert.AreEqual(5, p.Itens.ElementAt(1).Quantity);      //Verifica se o item continua na mesma posição
        }

        [TestMethod]
        public void Purchase_RemoveItem_Assert_TotalValue_ItemCount()
        {
            Purchase p = new();

            p.AddItem(new PurchaseItem(10, 1));
            p.AddItem(new PurchaseItem(20, 1));
            p.AddItem(new PurchaseItem(30, 1));
            p.AddItem(new PurchaseItem(40, 1));
            Assert.AreEqual(100, p.TotalValue);
            Assert.HasCount(4, p.Itens);

            p.RemoveItem(0);
            Assert.AreEqual(90, p.TotalValue);
            Assert.HasCount(3, p.Itens);

            p.RemoveItem(2);
            Assert.AreEqual(50, p.TotalValue);
            Assert.HasCount(2, p.Itens);

            p.RemoveItem(1);
            Assert.AreEqual(20, p.TotalValue);
            Assert.HasCount(1, p.Itens);

            p.RemoveItem(0);
            Assert.AreEqual(0, p.TotalValue);
            Assert.IsEmpty(p.Itens);
        }
    }
}