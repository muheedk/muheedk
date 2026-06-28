"""Tests for data_structures module."""

import pytest

from src.utils.data_structures import LRUCache, Queue, Stack


class TestStack:
    def test_push_and_pop(self):
        s = Stack()
        s.push(1)
        s.push(2)
        assert s.pop() == 2
        assert s.pop() == 1

    def test_peek(self):
        s = Stack()
        s.push(42)
        assert s.peek() == 42
        assert s.size() == 1

    def test_is_empty(self):
        s = Stack()
        assert s.is_empty() is True
        s.push(1)
        assert s.is_empty() is False

    def test_size(self):
        s = Stack()
        assert s.size() == 0
        s.push(1)
        s.push(2)
        assert s.size() == 2

    def test_pop_empty_raises(self):
        s = Stack()
        with pytest.raises(IndexError):
            s.pop()

    def test_peek_empty_raises(self):
        s = Stack()
        with pytest.raises(IndexError):
            s.peek()

    def test_lifo_order(self):
        s = Stack()
        for i in range(5):
            s.push(i)
        results = [s.pop() for _ in range(5)]
        assert results == [4, 3, 2, 1, 0]


class TestQueue:
    def test_enqueue_and_dequeue(self):
        q = Queue()
        q.enqueue(1)
        q.enqueue(2)
        assert q.dequeue() == 1
        assert q.dequeue() == 2

    def test_front(self):
        q = Queue()
        q.enqueue(42)
        assert q.front() == 42
        assert q.size() == 1

    def test_is_empty(self):
        q = Queue()
        assert q.is_empty() is True
        q.enqueue(1)
        assert q.is_empty() is False

    def test_size(self):
        q = Queue()
        assert q.size() == 0
        q.enqueue(1)
        q.enqueue(2)
        assert q.size() == 2

    def test_dequeue_empty_raises(self):
        q = Queue()
        with pytest.raises(IndexError):
            q.dequeue()

    def test_front_empty_raises(self):
        q = Queue()
        with pytest.raises(IndexError):
            q.front()

    def test_fifo_order(self):
        q = Queue()
        for i in range(5):
            q.enqueue(i)
        results = [q.dequeue() for _ in range(5)]
        assert results == [0, 1, 2, 3, 4]


class TestLRUCache:
    def test_put_and_get(self):
        cache = LRUCache(3)
        cache.put("a", 1)
        assert cache.get("a") == 1

    def test_missing_key(self):
        cache = LRUCache(3)
        assert cache.get("missing") is None

    def test_eviction(self):
        cache = LRUCache(2)
        cache.put("a", 1)
        cache.put("b", 2)
        cache.put("c", 3)
        assert cache.get("a") is None
        assert cache.get("b") == 2
        assert cache.get("c") == 3

    def test_access_refreshes(self):
        cache = LRUCache(2)
        cache.put("a", 1)
        cache.put("b", 2)
        cache.get("a")  # refresh "a"
        cache.put("c", 3)  # should evict "b"
        assert cache.get("b") is None
        assert cache.get("a") == 1

    def test_update_existing_key(self):
        cache = LRUCache(2)
        cache.put("a", 1)
        cache.put("a", 10)
        assert cache.get("a") == 10
        assert cache.size() == 1

    def test_size(self):
        cache = LRUCache(3)
        cache.put("a", 1)
        cache.put("b", 2)
        assert cache.size() == 2

    def test_capacity_property(self):
        cache = LRUCache(5)
        assert cache.capacity == 5

    def test_invalid_capacity_raises(self):
        with pytest.raises(ValueError):
            LRUCache(0)

    def test_negative_capacity_raises(self):
        with pytest.raises(ValueError):
            LRUCache(-1)
