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
global using Core.DTOs.Auth;
global using Core.Repositories.Contracts;
global using Core.Specifications.OpportunitySpecifications;
global using Core.Configurations;

// API Layer (DTOs, Helpers, Errors)
global using Core.DTOs.Attendance;
global using API.Errors;
global using Core.DTOs.Opportunity;
global using API.Middleware;

// Infrastructure Layer
global using Infrastructure;
global using Infrastructure.Data;
global using Infrastructure.Repositories;
global using Infrastructure.Services.External_Services;
global using Infrastructure.Services.Internal_Services;

// Mapster
global using Mapster;
global using MapsterMapper;
global using Core.DTOs.Profile;
global using API.Constants;
global using Core.Enums;
global using Core.Specifications;
global using Core.DTOs.VolunteerOpportunity;
global using Core.DTOs.DailyTask;
global using System.Text.Json.Serialization;
global using API.Extensions;
global using Core.Settings;
global using System.Text;
global using API.Helpers.Mapping;
global using StackExchange.Redis;
global using Core.Entities.Auth;
global using API.Hubs;
global using DotnetGeminiSDK;
global using Infrastructure.Services;
global using Microsoft.AspNetCore.Http.Connections;
global using Core.DTOs;
global using Core.DTOs.Statistics;
global using Core.Common;
global using Core.Constants;
