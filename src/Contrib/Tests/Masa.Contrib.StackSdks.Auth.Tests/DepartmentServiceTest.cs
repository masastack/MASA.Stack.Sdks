// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.Contrib.StackSdks.Auth.Tests;

[TestClass]
public class DepartmentServiceTest
{
    [TestMethod]
    public async Task TestGetListAsync()
    {
        var data = new List<DepartmentModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "root",
                IsRoot = true,
                Children = new List<DepartmentModel>
                {
                    new() { Id = Guid.NewGuid(), Name = "child" }
                }
            }
        };
        var requestUri = "api/department/list";
        var caller = new Mock<ICaller>();
        caller.Setup(provider => provider.GetAsync<List<DepartmentModel>>(requestUri, default)).ReturnsAsync(data).Verifiable();
        var departmentService = new DepartmentService(caller.Object);
        var result = await departmentService.GetListAsync();
        caller.Verify(provider => provider.GetAsync<List<DepartmentModel>>(requestUri, default), Times.Once);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("root", result[0].Name);
        Assert.IsTrue(result[0].IsRoot);
        Assert.AreEqual(1, result[0].Children.Count);
    }

    [TestMethod]
    public async Task TestGetListAsyncShouldReturnEmptyWhenCallerReturnsNull()
    {
        var requestUri = "api/department/list";
        var caller = new Mock<ICaller>();
        caller.Setup(provider => provider.GetAsync<List<DepartmentModel>>(requestUri, default)).ReturnsAsync((List<DepartmentModel>?)null);
        var departmentService = new DepartmentService(caller.Object);
        var result = await departmentService.GetListAsync();
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
}
