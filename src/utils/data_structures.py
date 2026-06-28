"""Custom data structure utilities."""

__all__ = [
    "Stack",
    "Queue",
    "LRUCache",
]

from collections import OrderedDict
from typing import Any, Optional


class Stack:
    """A simple stack (LIFO) implementation."""

    def __init__(self):
        self._items: list = []

    def push(self, item: Any) -> None:
        """Push an item onto the stack."""
        self._items.append(item)

    def pop(self) -> Any:
        """Remove and return the top item."""
        if self.is_empty():
            raise IndexError("Pop from empty stack")
        return self._items.pop()

    def peek(self) -> Any:
        """Return the top item without removing it."""
        if self.is_empty():
            raise IndexError("Peek at empty stack")
        return self._items[-1]

    def is_empty(self) -> bool:
        """Check if stack is empty."""
        return len(self._items) == 0

    def size(self) -> int:
        """Return number of items in the stack."""
        return len(self._items)


class Queue:
    """A simple queue (FIFO) implementation."""

    def __init__(self):
        self._items: list = []

    def enqueue(self, item: Any) -> None:
        """Add an item to the back of the queue."""
        self._items.append(item)

    def dequeue(self) -> Any:
        """Remove and return the front item."""
        if self.is_empty():
            raise IndexError("Dequeue from empty queue")
        return self._items.pop(0)

    def front(self) -> Any:
        """Return the front item without removing it."""
        if self.is_empty():
            raise IndexError("Front of empty queue")
        return self._items[0]

    def is_empty(self) -> bool:
        """Check if queue is empty."""
        return len(self._items) == 0

    def size(self) -> int:
        """Return number of items in the queue."""
        return len(self._items)


class LRUCache:
    """Least Recently Used cache with a fixed capacity."""

    def __init__(self, capacity: int):
        if capacity <= 0:
            raise ValueError("Capacity must be positive")
        self._capacity = capacity
        self._cache: OrderedDict = OrderedDict()

    def get(self, key: str) -> Optional[Any]:
        """Get value by key, returns None if not found."""
        if key not in self._cache:
            return None
        self._cache.move_to_end(key)
        return self._cache[key]

    def put(self, key: str, value: Any) -> None:
        """Insert or update a key-value pair."""
        if key in self._cache:
            self._cache.move_to_end(key)
        self._cache[key] = value
        if len(self._cache) > self._capacity:
            self._cache.popitem(last=False)

    def size(self) -> int:
        """Return current number of items in cache."""
        return len(self._cache)

    @property
    def capacity(self) -> int:
        """Return the cache capacity."""
        return self._capacity
