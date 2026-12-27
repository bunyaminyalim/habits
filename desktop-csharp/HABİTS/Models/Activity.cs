using System;
using System.Collections.Generic;
using System.Text;

namespace Habits.Models
{
    public abstract class Activity
    {
        private string title = "";
        private int rewardPoints;

        protected Activity(string title, int rewardPoints)
        {
            Title = title;
            RewardPoints = rewardPoints;
        }

        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Başlık boş olamaz.");
                }

                title = value.Trim();
            }
        }

        public int RewardPoints
        {
            get { return rewardPoints; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Puan 0'dan büyük olmalı.");
                }

                rewardPoints = value;
            }
        }

        // Her tür kendi yöntemiyle tamamlanır, bu yüzden gövdesi yok
        public abstract int Complete();

        // Varsayılan: silinebilir. İstediği tür bunu değiştirebilir
        public virtual bool CanBeDeleted
        {
            get { return true; }
        }
    }
}
