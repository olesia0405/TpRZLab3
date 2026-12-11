using Moq;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;
using ShoppingCart.Models;
using ShoppingCart.Tests.Datasets;
using ShoppingCart.Web.Areas.Admin.Controllers;
using System;
using System.Linq;
using System.Linq.Expressions;
using Xunit;

namespace ShoppingCart.Tests
{
    public class CategoryControllerTests
    {
        [Fact]
        public void GetCategories_All_ReturnAllCategories()
        {
            // Arrange
            Mock<ICategoryRepository> repositoryMock = new Mock<ICategoryRepository>();

            repositoryMock.Setup(r => r.GetAll(It.IsAny<string>()))
                .Returns(() => CategoryDataset.Categories);
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act
            var result = controller.Get();

            // Assert
            Assert.Equal(CategoryDataset.Categories, result.Categories);
        }

        [Fact]
        public void GetCategoryById_ValidId_ReturnsCategory()
        {
            // Arrange
            var expectedCategory = CategoryDataset.Categories.First();
            var repositoryMock = new Mock<ICategoryRepository>();
            repositoryMock.Setup(r => r.GetT(It.IsAny<Expression<Func<Category, bool>>>(), It.IsAny<string>()))
                .Returns(expectedCategory);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act
            var result = controller.Get(expectedCategory.Id);

            // Assert
            Assert.NotNull(result.Category);
            Assert.Equal(expectedCategory.Id, result.Category.Id);
            Assert.Equal(expectedCategory.Name, result.Category.Name);
        }

        [Fact]
        public void CreateUpdate_NewCategory_CallsAddAndSave()
        {
            // Arrange
            var newCategory = new Category { Id = 0, Name = "Electronics", DisplayOrder = 1 };
            var vm = new CategoryVM { Category = newCategory };

            var repositoryMock = new Mock<ICategoryRepository>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act
            controller.CreateUpdate(vm);

            // Assert
            repositoryMock.Verify(r => r.Add(newCategory), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }

        [Fact]
        public void CreateUpdate_ExistingCategory_CallsUpdateAndSave()
        {
            // Arrange
            var existingCategory = new Category { Id = 5, Name = "Books", DisplayOrder = 2 };
            var vm = new CategoryVM { Category = existingCategory };

            var repositoryMock = new Mock<ICategoryRepository>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act
            controller.CreateUpdate(vm);

            // Assert
            repositoryMock.Verify(r => r.Update(existingCategory), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }

        [Fact]
        public void CreateUpdate_InvalidModelState_ThrowsExceptionWithoutSaving()
        {
            // Arrange
            var vm = new CategoryVM { Category = new Category() };
            var repositoryMock = new Mock<ICategoryRepository>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);

            var controller = new CategoryController(mockUnitOfWork.Object);
            controller.ModelState.AddModelError("Name", "Name is required");

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => controller.CreateUpdate(vm));
            Assert.Equal("Model is invalid", ex.Message);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Never);
        }

        [Fact]
        public void DeleteData_ValidId_RemovesCategoryAndSaves()
        {
            // Arrange
            var categoryToDelete = CategoryDataset.Categories.First();
            var repositoryMock = new Mock<ICategoryRepository>();
            repositoryMock.Setup(r => r.GetT(It.IsAny<Expression<Func<Category, bool>>>(), It.IsAny<string>()))
                .Returns(categoryToDelete);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act
            controller.DeleteData(categoryToDelete.Id);

            // Assert
            repositoryMock.Verify(r => r.Delete(categoryToDelete), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }

        [Fact]
        public void DeleteData_NonExistentId_ThrowsExceptionWithoutSaving()
        {
            // Arrange
            var repositoryMock = new Mock<ICategoryRepository>();
            repositoryMock.Setup(r => r.GetT(It.IsAny<Expression<Func<Category, bool>>>(), It.IsAny<string>()))
                .Returns((Category)null);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.Category).Returns(repositoryMock.Object);
            var controller = new CategoryController(mockUnitOfWork.Object);

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => controller.DeleteData(999));
            Assert.Equal("Category not found", ex.Message);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Never);
        }
    }
}