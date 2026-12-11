using Moq;
using ShoppingCart.DataAccess.Repositories;
using ShoppingCart.DataAccess.ViewModels;
using ShoppingCart.Models;
using ShoppingCart.Utility;
using ShoppingCart.Web.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Xunit;

namespace ShoppingCart.Tests
{
    public class OrderControllerTests
    {
        [Fact]
        public void OrderDetails_ValidOrderId_ReturnsOrderVMWithHeaderAndDetails()
        {
            // Arrange
            int orderId = 10;
            var expectedHeader = new OrderHeader { Id = orderId, Name = "Olesia Zubenko", OrderStatus = OrderStatus.StatusPending };
            var expectedDetails = new List<OrderDetail>
            {
                new OrderDetail { Id = 1, OrderHeaderId = orderId, Count = 2, Price = 500 },
                new OrderDetail { Id = 2, OrderHeaderId = 99, Count = 1, Price = 300 }
            };

            var orderHeaderMock = new Mock<IOrderHeaderRepository>();
            orderHeaderMock.Setup(r => r.GetT(It.IsAny<Expression<Func<OrderHeader, bool>>>(), It.IsAny<string>()))
                .Returns(expectedHeader);

            var orderDetailMock = new Mock<IOrderDetailRepository>();
            orderDetailMock.Setup(r => r.GetAll(It.IsAny<string>()))
                .Returns(expectedDetails);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.OrderHeader).Returns(orderHeaderMock.Object);
            mockUnitOfWork.Setup(uow => uow.OrderDetail).Returns(orderDetailMock.Object);

            var controller = new OrderController(mockUnitOfWork.Object);

            // Act
            var result = controller.OrderDetails(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(orderId, result.OrderHeader.Id);
            Assert.Single(result.OrderDetails);
        }

        [Fact]
        public void SetToInProcess_ValidOrder_UpdatesStatusAndSaves()
        {
            // Arrange
            var vm = new OrderVM { OrderHeader = new OrderHeader { Id = 12 } };
            var orderHeaderMock = new Mock<IOrderHeaderRepository>();
            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.OrderHeader).Returns(orderHeaderMock.Object);

            var controller = new OrderController(mockUnitOfWork.Object);

            // Act
            controller.SetToInProcess(vm);

            // Assert
            orderHeaderMock.Verify(r => r.UpdateStatus(12, OrderStatus.StatusInProcess, null), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }

        [Fact]
        public void SetToShipped_ValidTrackingData_UpdatesCarrierTrackingAndStatus()
        {
            // Arrange
            var header = new OrderHeader
            {
                Id = 15,
                Carrier = "Nova Poshta",
                TrackingNumber = "20450000123456"
            };
            var vm = new OrderVM { OrderHeader = header };

            var orderHeaderMock = new Mock<IOrderHeaderRepository>();
            orderHeaderMock.Setup(r => r.GetT(It.IsAny<Expression<Func<OrderHeader, bool>>>(), It.IsAny<string>()))
                .Returns(header);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.OrderHeader).Returns(orderHeaderMock.Object);

            var controller = new OrderController(mockUnitOfWork.Object);

            // Act
            controller.SetToShipped(vm);

            // Assert
            Assert.Equal(OrderStatus.StatusShipped, header.OrderStatus);
            Assert.NotEqual(default(DateTime), header.DateOfShipping);
            orderHeaderMock.Verify(r => r.Update(header), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }

        [Fact]
        public void SetToCancelOrder_UnpaidOrder_UpdatesStatusToCancelledWithoutRefund()
        {
            // Arrange
            var header = new OrderHeader
            {
                Id = 20,
                PaymentStatus = PaymentStatus.StatusPending
            };
            var vm = new OrderVM { OrderHeader = header };

            var orderHeaderMock = new Mock<IOrderHeaderRepository>();
            orderHeaderMock.Setup(r => r.GetT(It.IsAny<Expression<Func<OrderHeader, bool>>>(), It.IsAny<string>()))
                .Returns(header);

            var mockUnitOfWork = new Mock<IUnitOfWork>();
            mockUnitOfWork.Setup(uow => uow.OrderHeader).Returns(orderHeaderMock.Object);

            var controller = new OrderController(mockUnitOfWork.Object);

            // Act
            controller.SetToCancelOrder(vm);

            // Assert
            orderHeaderMock.Verify(r => r.UpdateStatus(20, OrderStatus.StatusCancelled, null), Times.Once);
            mockUnitOfWork.Verify(uow => uow.Save(), Times.Once);
        }
    }
}