namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessCard
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessCard(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Card> LoadAllCards()
        {
            return _dbContext.Cards.ToList();
        }

        public void InsertCard(string cardName, string cardType, decimal cardPrice, string unitLot, int inventoryNumber)
        {
            var card = new Card
            {
                Name = cardName,
                CategoryName = cardType,
                PriceUnit = cardPrice,
                UnitLot = unitLot,
                InventoryNumber = inventoryNumber
            };
            _dbContext.Cards.Add(card);
            _dbContext.SaveChanges();
        }

        public void UpdateCard(int cardID, string cardName, string cardType, decimal cardPrice, string unitLot, int inventoryNumber)
        {
            var card = _dbContext.Cards.FirstOrDefault(x => x.CardID == cardID);
            if (card != null)
            {
                card.Name = cardName;
                card.CategoryName = cardType;
                card.PriceUnit = cardPrice;
                card.UnitLot = unitLot;
                card.InventoryNumber = inventoryNumber;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteCard(int cardID)
        {
            var card = _dbContext.Cards.FirstOrDefault(x => x.CardID == cardID);
            if (card != null)
            {
                _dbContext.Cards.Remove(card);
                _dbContext.SaveChanges();
            }
        }
    }
}
