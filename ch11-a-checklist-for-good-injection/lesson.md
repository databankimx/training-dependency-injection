# 11. A Checklist for Good Injection

Over ten chapters you have met a set of rules. Pass the parts in. Keep the composition root in one place. Depend on abstractions. Choose lifetimes with care. Keep settings out of the parts. Test with fakes. Avoid the service locator. Log through a logger that is passed in. Each rule was explained when it first came up, but a rule is easy to forget when you are reading a class you did not write.

This chapter turns the rules into questions you can ask of any class and its constructor. You will review a class that breaks several of them, then change it until it passes.

The chapter has two runnable steps and a summary. The first step reads a class and finds what it hides. The second step changes the class, shows that the output stays the same, and uses a fake to test one part.

Both languages use only their standard libraries here, so there are no packages to restore. Each C# step has its own project file, and both projects are in the tutorial's solution, grouped under this chapter.

---
