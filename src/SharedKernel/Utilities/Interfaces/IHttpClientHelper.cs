using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using SharedKernel;

namespace SharedKernel.Utilities.Interfaces;

public interface IHttpClientHelper
{
	   Task<T?> MakeAPIRequestAsync<T>(
		   string url,
		   HttpMethod method,
		   object? payload = null,
		   Dictionary<string, string>? headers = null,
		   bool isForm = false,
		   TimeSpan? timeout = null);

	   Task<T?> MakeAPIRequestAsync<T>(
		   Uri url,
		   HttpMethod method,
		   object? payload = null,
		   Dictionary<string, string>? headers = null,
		   bool isForm = false,
		   TimeSpan? timeout = null);

	   Task<string?> MakeXmlRequestAsync(
		   string url,
		   HttpMethod method,
		   string? payload = null,
		   Dictionary<string, string>? headers = null,
		   TimeSpan? timeout = null);

	   Task<string?> MakeXmlRequestAsync(
		   Uri url,
		   HttpMethod method,
		   string? payload = null,
		   Dictionary<string, string>? headers = null,
		   TimeSpan? timeout = null);
}
