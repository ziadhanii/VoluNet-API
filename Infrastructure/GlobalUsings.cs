global using System.Collections.Concurrent;
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Claims;
global using System.Security.Cryptography;
global using System.Text;
global using System.Reflection;
global using Core;
global using Core.Entities;
global using Core.Entities.Auth;
global using Core.Interfaces;
global using Core.Specifications;
global using Core.DTOs.Auth;
global using Core.Settings;
global using Infrastructure.Data;
global using Infrastructure.Repositories;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Http;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
global using Microsoft.AspNetCore.Hosting;
global using MailKit.Net.Smtp;
global using MailKit.Security;
global using MimeKit;
global using StackExchange.Redis;
global using Google.Apis.Auth;
global using Microsoft.Extensions.Configuration;
global using Tweetinvi;
global using Tweetinvi.Models;
global using Core.Common;
global using Core.Enums;
global using Core.Constants;
global using Core.DTOs.Volunteer;
global using Core.DTOs.Pagination;

// System Libraries


// Core Layer

// Infrastructure Layer

// Microsoft Libraries

// API Layer

// External Libraries

// External APIs
