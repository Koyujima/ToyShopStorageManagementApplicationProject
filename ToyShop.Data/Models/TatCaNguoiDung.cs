using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using ToyShop.Data.Models.Entity;
using ToyShopStorageManagementApplication.Data;

namespace ToyShopStorageManagementApplication.Models
{
    public class TatCaNguoiDung
    {
        public ObservableCollection<NguoiDung> NguoiDungs = new ObservableCollection<NguoiDung>();
        
        public async Task LoadNguoiDungAsync()
        {
            await using var db = new ToyShopDbContext(new DbContextOptions<ToyShopDbContext>());
            var rows = await db.NguoiDungs.AsNoTracking().ToListAsync();

            NguoiDungs.Clear();
            foreach(var item in rows)
            {
                NguoiDungs.Add(item);
            }
        }
    }
}
