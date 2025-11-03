using UxComexStore.Models;
using Xunit;

namespace UxComexStore.Tests
{
    public class ClientTests
    {
        [Fact]
        public void CheckValid_ShouldReturnTrue_ForValidClient() 
        {
            //Act
            var client = new Client();

            //Arrange
            client.Name = "John James";
            client.Email = "john@email.com";

            //Assert
            Assert.True(client.IsValid());
        }

        [Fact]
        public void CheckValid_ShouldReturnFalse_ForInvalidClient() 
        {

            //Act
            var client = new Client();

            //Arrange
            client.Name = "";
            client.Email = "johnemail.com";

            //Assert
            Assert.False(client.IsValid()); ;
        }

    }
}
