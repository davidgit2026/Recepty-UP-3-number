
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Windows.Automation;
using System.Windows.Media.Media3D;

namespace Recepty
{
    public enum Difficulty
    {
        Easy, Medium, Hard
    }
    public class Recipe
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CategoruId { get; set; }
        public int Cooktimeminutes {  get; set; }
        public Difficulty difficulty { get; set; }
        public DateTime Createdat {  get; set; }
        public Ingredient? Ingredients {  get; set; }
        public Recipestep? Steps {  get; set; }
    }
    public class Ingredient
    {
        public int Id {  set; get; }
        public string? Name {  get; set; }
    }
    public class Category
    {
        public int Id { set; get; }
        public string? Name {  get; set; }
    }
    public class Recipestep
    {
        public int Id { set; get; }
        public int Recipeid {  set; get; }
        public int Stepnumber{  get; set; }
        public string? Text {  get; set; }
    }
    public class MyDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)=> options.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=davaRecipes");
        public DbSet<Recipe>  recipes{ get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Ingredient> ingredients{ get; set; }
        public DbSet<Recipestep> recipesteps{ get; set; }
    }
}