// System Libraries

global using System.Security.Claims;
global using System.ComponentModel.DataAnnotations;
global using System.Net;
global using System.Text.Json;
global using System.Reflection;

// Microsoft Libraries
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.OpenApi.Models;

// Core and Application\
global using Core;
global using Core.Entities;
global using Core.Interfaces;
global using Core.Models.Auth;
global using Core.Repositories.Contracts;
global using Core.Specifications.OpportunitySpecifications;
global using Core.Configurations;

// API Layer (DTOs, Helpers, Errors)
global using API.DTOs;
global using API.Errors;
global using API.DTOs.Opportunity;
global using API.Helpers;
global using API.Middleware;

// Infrastructure Layer
global using Infrastructure;
global using Infrastructure.Data;
global using Infrastructure.Repositories;
global using Infrastructure.Services.External_Services;
global using Infrastructure.Services.Internal_Services;

// AutoMapper
global using AutoMapper;
global using API.DTOs.External_Login;
global using API.DTOs.Profile;
global using Core.Constants;
global using Core.Specifications;
global using API.DTOs.VolunteerOpportunity;
global using API.DTOs.DailyTask;
global using System.Text.Json.Serialization;
global using Infrastructure.Services.External_Services.SignalR;
global using API.Extensions;
global using Infrastructure.Settings;

global using System.Text;
global using API.Helpers.Mapping;
global using API.Helpers.Swagger;
global using StackExchange.Redis;