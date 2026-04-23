using AutoMapper;
using BusinessLogic.Managers;
using BusinessLogic.Models;
using DataAccess.IRepository;
using Moq;
using Xunit;

namespace BusinessLogic.Tests
{
    public class UserManagerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UserManager _userManager;

        public UserManagerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _mapperMock = new Mock<IMapper>();
            _userManager = new UserManager(_userRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task Add_ShouldReturnNewUserId_WhenUserIsAddedSuccessfully()
        {
            // Arrange
            var businessUser = new User { UserName = "testuser" };
            var dataAccessUser = new DataAccess.Models.User { UserName = "testuser" };
            int expectedId = 1;

            _mapperMock.Setup(m => m.Map<DataAccess.Models.User>(businessUser))
                       .Returns(dataAccessUser);

            _userRepositoryMock.Setup(r => r.Add(dataAccessUser))
                               .ReturnsAsync(expectedId);

            // Act
            var result = await _userManager.Add(businessUser);

            // Assert
            Assert.Equal(expectedId, result);
            _mapperMock.Verify(m => m.Map<DataAccess.Models.User>(businessUser), Times.Once);
            _userRepositoryMock.Verify(r => r.Add(dataAccessUser), Times.Once);
        }
    }
}
