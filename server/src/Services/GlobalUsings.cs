global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Text;
global using System.Threading.Tasks;

// Model Layer - Base
global using Domain.Abstractions.Dtos;

// Infrastructure (Optional, if needed broadly)
// global using Core.Infrastructure;

global using Domain.Entities.Apply;
global using Domain.Entities.Article;
global using Domain.Entities.Manager;
global using Domain.Entities.Member;
global using Domain.Entities.OAuth;
global using Domain.Entities.Order;
global using Domain.Entities.System;

// Module: Learning
global using Domain.Entities.Learning;
global using Domain.Dtos.Learning;

// Module: Testing
global using Domain.Entities.Testing;
global using Domain.Dtos.Testing;
global using Domain.Dtos.Article;
global using Domain.Dtos.Common;
global using Domain.Dtos.Config;
global using Domain.Dtos.Login;
global using Domain.Dtos.Manager;
global using Domain.Dtos.Member;
global using Domain.Dtos.Order;
global using Domain.Dtos.System;

// Module: Site
global using Domain.Entities.Site;
global using Domain.Dtos.Site;

// Module: Payment
global using Domain.Payment;
global using Domain.Dtos.Payment;

// Module: Site
global using Contracts.Site;

// Module: Payment
global using Contracts.Payment;

global using Services.Shared.Foundation;
