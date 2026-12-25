# GN50-C#OOP03PracticeTask

## Source

OOP Session 03 practice task

## What this assignment covers

The base PaymentMethod holds a Balance that outside code can read but not set, a virtual Charge returns false when the money is not enough, DebitCard uses the default behaviour untouched, CreditCard overrides Charge to allow a negative balance down to its limit, and ProcessPayment charges any payment method without knowing its type.

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

OOP 03 practice task - payment system.

`Program.cs` holds every answer inside a `#region` block with the assignment's own text above it.
`main` carries the project scaffolding, `Dev` is the working base, and the answers are committed on
`Assignment`, one commit per requirement, with a pull request from `Assignment` into `Dev`.

Build and run:

```
dotnet run
```
