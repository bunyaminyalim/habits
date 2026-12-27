using System;
using System.Collections.Generic;
using System.Text;
using Habits.Models;

namespace Habits.Data
{
    public static class DefaultHabits
    {
        public static readonly Dictionary<Category, List<HabitDefinition>> All = new Dictionary<Category, List<HabitDefinition>>
        {
            { Category.Sportif, new List<HabitDefinition>
                {
                    new HabitDefinition("Koşu", 15, 500),
                    new HabitDefinition("Yüzme", 20, 500),
                    new HabitDefinition("Bisiklet", 18, 500),
                    new HabitDefinition("Yoga", 10, 300),
                    new HabitDefinition("Ağırlık Antrenmanı", 20, 500)
                }
            },
            { Category.Sanatsal, new List<HabitDefinition>
                {
                    new HabitDefinition("Resim Yapma", 12, 400),
                    new HabitDefinition("Gitar Çalma", 10, 400),
                    new HabitDefinition("Yazı Yazma", 10, 400),
                    new HabitDefinition("Fotoğrafçılık", 8, 300),
                    new HabitDefinition("El Sanatları", 10, 300)
                }
            },
            { Category.Zihinsel, new List<HabitDefinition>
                {
                    new HabitDefinition("Kitap Okuma", 10, 400),
                    new HabitDefinition("Meditasyon", 8, 300),
                    new HabitDefinition("Yeni Dil Öğrenme", 12, 500),
                    new HabitDefinition("Satranç", 10, 300),
                    new HabitDefinition("Günlük Tutma", 5, 200)
                }
            },
            { Category.Biyolojik, new List<HabitDefinition>
                {
                    new HabitDefinition("8 Saat Uyku", 10, 300),
                    new HabitDefinition("Bol Su İçme", 5, 200),
                    new HabitDefinition("Sağlıklı Beslenme", 10, 300),
                    new HabitDefinition("Sigara Bırakma", 20, 500),
                    new HabitDefinition("Düzenli Check-up", 15, 300)
                }
            },
            { Category.Sosyal, new List<HabitDefinition>
                {
                    new HabitDefinition("Aile Ziyareti", 15, 300),
                    new HabitDefinition("Arkadaşlarla Buluşma", 10, 300),
                    new HabitDefinition("Gönüllü Çalışma", 20, 400),
                    new HabitDefinition("Yeni İnsanlarla Tanışma", 10, 300),
                    new HabitDefinition("Telefon Yerine Yüz Yüze Sohbet", 8, 200)
                }
            }
        };
    }
}
