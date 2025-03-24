using HSEBank.Factories;
using HSEBank.Domain;
using HSEBank.Repositories;

namespace HSEBank.Facades
{
    public class CategoryFacade
    {
        private readonly CategoryRepository _repository;
        
        public CategoryFacade(CategoryRepository repo)
        {
            _repository = repo;
        }
        
        public Category CreateCategory(string type, string name)
        {
            var category = DomainFactory.CreateCategory(type, name);
            _repository.Add(category);
            return category;
        }
        
        public void UpdateCategory(Category category)
        {
            _repository.Update(category);
        }
        
        public void DeleteCategory(string categoryId)
        {
            _repository.Delete(categoryId);
        }
        
        public List<Category> ListCategories()
        {
            return _repository.ListAll();
        }
        
        public Category GetCategory(string categoryId)
        {
            return _repository.Get(categoryId);
        }
        
        public Category GetCategoryByNameAndType(string name, string type)
        {
            return _repository.FindByNameAndType(name, type);
        }
    }
}