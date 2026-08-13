global using Kernel.AspNetCore.Extensions;
global using Kernel.SharedKernel.Entities;
global using Microsoft.EntityFrameworkCore;
global using Notification.Domain.Entities;
global using Notification.Infrastructure.NotificationDB;
global using Notification.Application.Interfaces;
global using Notification.Infrastructure.Reposatories;
global using Notification.Infrastructure.UnitOfWork;
global using Notification.Infrastructure.Servics;
global using MediatR;
global using Kernel.SharedKernel.Results;
global using FluentValidation;
global using BuildingBlocks.Messaging.RabbitMQ;
global using BuildingBlocks.Messaging.RabbitMQ.Interfaces;
global using RabbitMQ.Client.Events;
global using System.Text;
global using System.Text.Json;
global using BuildingBlocks.Messaging.DependencyInjection;
global using Notification.API.Hubs;
global using Microsoft.AspNetCore.SignalR;
global using BuildingBlocks.Messaging.Contracts.Employee.CheckOut;
global using Notification.Application.CQRS.Command.NotificationCommand.CreateNotification;
global using BuildingBlocks.Messaging.Contracts.Employee.CheckIn;



