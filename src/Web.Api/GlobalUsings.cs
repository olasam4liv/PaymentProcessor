global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Reflection;
global using System.Threading;
global using System.Threading.Tasks;

global using Microsoft.AspNetCore.Builder;
global using Microsoft.AspNetCore.Http;
global using Microsoft.AspNetCore.Routing;
global using Microsoft.AspNetCore.Authentication.JwtBearer;

global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Options;

global using Microsoft.OpenApi;

global using Web.Api;
global using Web.Api.Extensions;
global using Web.Api.Infrastructure;
global using Web.Api.Infrastructure.Options;

// Common cross-layer namespaces used by Web.Api endpoints
global using Application.Abstractions.Messaging;
global using Application.Users.Register;
global using SharedKernel.Helper;
global using SharedKernel;
global using System.Text.RegularExpressions;
global using Serilog.Enrichers.Sensitive;
global using System.Diagnostics;
global using System.Net;
global using System.Text;
global using System.Text.Json;
global using Application.Abstractions.Authentication;
global using Domain.Responses;
global using Microsoft.Extensions.Primitives;
global using SharedKernel.Utilities;
global using Serilog.Context;
global using Application.ApiClients.Commands.Register;
global using Microsoft.OpenApi.Models;
global using Application.ApiClients.Commands.Profile;
global using Application.ApiClients.Queries.Validate;
global using Application.ApiClients.Commands.Revoke;
global using Application.Authentication.Clients;
global using Domain.BaseDtos;
global using Domain.BaseEntities;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Filters;
global using Application.Users.GetById;
global using Asp.Versioning;
global using Domain.Dtos;
global using Web.Api.Filters;
