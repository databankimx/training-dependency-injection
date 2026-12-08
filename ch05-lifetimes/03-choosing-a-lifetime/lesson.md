# Choosing a Lifetime

The last two steps showed the three lifetimes and one trap. This step is about choosing. Nothing runs here. You are reading the rules, and the questions to ask about each part.

Start with one question for each part: how long does the work it does need it? Then pick the lifetime that matches.

| Lifetime | Lives for | Use it for |
|---|---|---|
| Transient | Until the caller is done with it | Small parts with no state to keep, where a fresh copy is cheap. |
| Singleton | The whole program | Parts that are costly to make, or that every caller should share. They must be safe for many callers at once. |
| Scoped | One unit of work, such as one order | State that belongs to one piece of work, and is discarded when the work ends. |

### The rule that prevents the trap

A longer-lived object must not hold a shorter-lived one. A singleton must not hold a scoped object, and a scoped object must not hold a transient one that it expects to keep fresh. If a longer-lived object needs a shorter-lived one, it should receive it when it is needed, as in the fixed storefront from the last step.

### Questions to ask about each part

* Does it keep any state from one call to the next? If not, a transient part is usually the simplest choice.
* Is it expensive to make, or is it meant to be the same for everyone? Then it is a candidate for a singleton, and it must be safe to share.
* Does it belong to one order, one request, or one other unit of work? Then it is scoped, and it must not be kept by anything that lives longer.
* Does the class that holds it live longer than the part? If so, the part is captive, and it needs a different lifetime or a different way of arriving.

> **Aside: the lifetime is a promise you make to the rest of the program.** Choosing singleton says that one copy is safe for everyone. Choosing scoped says that the part will be thrown away at the end of its work. Those promises are easy to break without noticing, so write them down in the code's comments or in your own notes.

> **Common mistake.** Choosing singleton for everything, because one copy seems efficient. A singleton that keeps any per-order state will mix one customer's data into another's.

---
