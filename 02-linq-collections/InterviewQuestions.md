# Interview Questions — Collections and LINQ

Answer these out loud, without notes.

## Level 1: Basics

1. **Array vs List\<T\>** — when would you use each?
2. **List\<T\> vs LinkedList\<T\>** — what are the tradeoffs?
3. **Dictionary\<K,V\> vs HashSet\<T\>** — when do you pick one over the other?
4. **IEnumerable\<T\> vs IQueryable\<T\>** — what's the difference?
5. What is **deferred execution**? Give an example.
6. When does **LINQ execute**? What triggers execution?
7. What is the danger of calling **ToList too early**?
8. What is the danger of **not calling ToList** at all?

## Level 2: Performance

9. Why is **Dictionary lookup O(1)** in most cases?
10. What is **collision resolution** in a hash table?
11. What does **Select** do? Does it execute immediately?
12. What is the difference between **First** and **Single**?
13. What is the difference between **First** and **FirstOrDefault**?
14. How does **GroupBy** work in LINQ?
15. What does **SelectMany** do? Show an example.
16. What is **LINQ query syntax** vs **fluent syntax**? Which do you prefer?

## Level 3: Traps

17. What happens when you **enumerate an IEnumerable twice**?
18. How can LINQ cause **hidden performance issues**?
19. Why does **Count() on IEnumerable** enumerate the entire sequence?
20. How does **OrderBy** affect memory usage?
