# ECommerceMicroservices

A containerized e-commerce application built using ASP.NET Core and .NET, demonstrating microservices architecture, inter-service communication, and resilient HTTP communication.

The project currently consists of two independent services:

- OrderService: Handles order-related operations and communicates with InventoryService.
- InventoryService: Provides product inventory and stock information.

Both services run independently in Docker containers and communicate over an internal Docker Compose network.

> Development note: The current implementation uses ASP.NET Core Minimal APIs. The services will progressively evolve towards controller-based APIs and a more structured application architecture.