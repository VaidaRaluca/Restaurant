using Restaurant.DAL;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class MenuBLL
    {
        private readonly MenuDAL menuDAL;

        public ObservableCollection<Menu> MenuList { get; private set; } = new();

        public MenuBLL()
        {
            menuDAL = new MenuDAL();
        }

        public async Task LoadMenus()
        {
            var list = await menuDAL.GetAllMenusAsync();
            MenuList = new ObservableCollection<Menu>(list);
        }

        // CREATE
        public async Task AddMenu(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Menu name cannot be empty");

            if (await menuDAL.MenuExistsByNameAsync(name))
                throw new InvalidOperationException("Menu already exists");

            var newMenu = new Menu { MenuName = name };
            await menuDAL.AddMenuAsync(newMenu);
            MenuList.Add(newMenu);
        }

        // READ
        public async Task<Menu> GetMenuById(int id)
        {
            if (!await menuDAL.MenuExistsByIdAsync(id))
                throw new InvalidOperationException("Menu doesn't exist");

            return await menuDAL.GetMenuByIdAsync(id);
        }

        public async Task<List<Menu>> GetMenusByCategoryId(int categoryId)
        {
            return await menuDAL.GetMenusByCategoryIdAsync(categoryId);
        }


        public async Task<List<Menu>> GetAllMenus()
        {
            return await menuDAL.GetAllMenusAsync();
        }

        // UPDATE
        public async Task UpdateMenu(Menu menu)
        {
            await menuDAL.UpdateMenuAsync(menu);
        }

        // DELETE
        public async Task DeleteMenu(Menu menu)
        {
            await menuDAL.DeleteMenuAsync(menu);
            MenuList.Remove(menu);
        }
    }
}
