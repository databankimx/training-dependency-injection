# 3. Abstractions

In the last chapter you passed a payment gateway into the order service, and then swapped it for one that declined every charge. The service did not change. This chapter explains why. The service depends on a contract, not on a particular class. The name for that contract is an abstraction. In C# an abstraction is an interface, and in Python it is a protocol.

The order application already has one contract for each of its five dependencies. In C# they sit in the Ports folder. In Python they are in `ports.py`.

This chapter has three steps and a summary. The first reads two of the contracts. The second runs a class that fits the clock's contract. The third runs a gateway that fits the payment gateway's contract and records each charge. Each step that runs code has its whole program in the Source tab, in C# and in Python, and the lesson breaks that code into pieces.

**Libraries.** The examples use the order application from the samples folder, in both languages. No other packages are needed.

---
