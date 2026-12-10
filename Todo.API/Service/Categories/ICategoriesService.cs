using ToDo.API.DTOs.Categories;
using ToDo.API.Models;

namespace ToDo.API.Service.Categories
{
    public interface ICategoriesService
    {
        CategoriesItem Add(CreateCategoriesDto item, int userId);
        IEnumerable<CategoriesItem> GetAll(int userId);
        CategoriesItem? Find(int id_categories, int userId);
        CategoriesItem? Remove(int id_categories, int userId);
        CategoriesItem? Update(int id_categories, UpdateCategoriesDto item, int userId);
    }
}
