# Eniject

**Eniject** is a lightweight dependency container focused on **minimal allocations**, **predictable runtime**, and **high performance**.

---

## Overview

Eniject provides a simple and controlled way to register and resolve dependencies.
The container is focused on runtime efficiency and explicit lifecycle management.

Dependency registration is performed through factories. Automatic factory generation may be added in the future.

---

## Features

- Singleton / Transient lifetime
- Scoped resolution
- Registration by type
- Registration by key
- Explicit factories (`IFactory`)
- Registration via instance
- TryResolve / Resolve API
- Zero-allocation keys (`DependencyKey`)
- Cyclic dependency detection (DEBUG)
- No runtime reflection

---

## Creating a Context

All registrations are performed through `DependencyContext`.

```csharp
var context = new DependencyContext();
```

---

## Installing Dependencies via Installer

To group registrations, implement the `Installer` interface.

```csharp
public sealed class GameInstaller : Installer
{
    public void Install(IDependencyRegister register)
    {
        register.Register<Player>(Lifetime.Singleton)
                .FromFactory(r => new Player());

        register.Register<Weapon>(Lifetime.Transient)
                .FromFactory(r => new Weapon());
    }
}
```

Usage:

```csharp
var context = new DependencyContext();
new GameInstaller().Install(context);
```

---

## Registering Dependencies

### Singleton

```csharp
context.Register<Service>(Lifetime.Singleton)
       .FromFactory(r => new Service());
```

### Transient

```csharp
context.Register<Service>(Lifetime.Transient)
       .FromFactory(r => new Service());
```

---

## FromFactory

Create objects using a factory.

```csharp
context.Register<Foo>(Lifetime.Transient)
       .FromFactory(r => new Foo(r.Resolve<Bar>()));
```

You can also implement `IFactory<T>`:

```csharp
class FooFactory : IFactory<Foo>
{
    public Foo Create(Type type, IDependencyResolver resolver)
    {
        return new Foo();
    }
}
```

---

## FromInstance

Register an existing instance (only for `Singleton`).

```csharp
var config = new Config();
context.Register<Config>(Lifetime.Singleton)
       .FromInstance(config);
```

---

## As / AsSelf

Register as an interface or base type.

```csharp
context.Register<Service>(Lifetime.Singleton)
       .As<IService>()
       .FromFactory(r => new Service());
```

Register as self:

```csharp
context.Register<Service>(Lifetime.Singleton)
       .AsSelf()
       .FromFactory(r => new Service());
```

---

## Registration with Keys

Any type can be used as a key (`int`, `string`, `enum`, etc.).

```csharp
context.Register<Service>(Lifetime.Singleton, MyKeys.Main)
       .FromFactory(r => new Service());
```

Resolve:

```csharp
var service = resolver.Resolve<Service, MyKeys>(MyKeys.Main);
```

---

## Build and Resolve

Create the container:

```csharp
using var resolver = context.BuildMapped();
```

Resolve:

```csharp
var service = resolver.Resolve<IService>();
```

TryResolve:

```csharp
if (resolver.TryResolve<IService>(out var service))
{
    // use service
}
```

---

## Scoped Contexts

```csharp
using var root = context.BuildMapped();
using var scope = context.BuildMappedScope(root);

var service = scope.Resolve<IService>();
```

---

## Lifecycle

- **Singleton** — one instance per container
- **Transient** — new instance on each resolve
- All `IDisposable` singleton objects are disposed on `Dispose`

---

## Debugging

In `DEBUG` build, the container tracks the resolution chain and detects cyclic dependencies.

In `RELEASE` build, debugging logic is disabled.

---

## License

MIT

