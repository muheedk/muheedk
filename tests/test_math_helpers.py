"""Tests for math_helpers module."""

import pytest

from src.utils.math_helpers import (
    clamp,
    factorial,
    fibonacci,
    gcd,
    is_prime,
    lcm,
    mean,
    median,
    standard_deviation,
)


class TestClamp:
    def test_within_range(self):
        assert clamp(5, 0, 10) == 5

    def test_below_min(self):
        assert clamp(-5, 0, 10) == 0

    def test_above_max(self):
        assert clamp(15, 0, 10) == 10

    def test_at_min(self):
        assert clamp(0, 0, 10) == 0

    def test_at_max(self):
        assert clamp(10, 0, 10) == 10

    def test_float_values(self):
        assert clamp(3.7, 1.5, 5.5) == 3.7


class TestFactorial:
    def test_zero(self):
        assert factorial(0) == 1

    def test_one(self):
        assert factorial(1) == 1

    def test_five(self):
        assert factorial(5) == 120

    def test_ten(self):
        assert factorial(10) == 3628800

    def test_negative_raises(self):
        with pytest.raises(ValueError):
            factorial(-1)


class TestFibonacci:
    def test_zero(self):
        assert fibonacci(0) == []

    def test_one(self):
        assert fibonacci(1) == [0]

    def test_two(self):
        assert fibonacci(2) == [0, 1]

    def test_seven(self):
        assert fibonacci(7) == [0, 1, 1, 2, 3, 5, 8]

    def test_negative(self):
        assert fibonacci(-1) == []


class TestIsPrime:
    def test_two(self):
        assert is_prime(2) is True

    def test_three(self):
        assert is_prime(3) is True

    def test_four(self):
        assert is_prime(4) is False

    def test_large_prime(self):
        assert is_prime(97) is True

    def test_large_composite(self):
        assert is_prime(100) is False

    def test_one(self):
        assert is_prime(1) is False

    def test_zero(self):
        assert is_prime(0) is False

    def test_negative(self):
        assert is_prime(-7) is False


class TestGcd:
    def test_basic(self):
        assert gcd(12, 8) == 4

    def test_coprime(self):
        assert gcd(7, 13) == 1

    def test_same_number(self):
        assert gcd(5, 5) == 5

    def test_one_zero(self):
        assert gcd(5, 0) == 5

    def test_negative_values(self):
        assert gcd(-12, 8) == 4


class TestLcm:
    def test_basic(self):
        assert lcm(4, 6) == 12

    def test_coprime(self):
        assert lcm(3, 7) == 21

    def test_same_number(self):
        assert lcm(5, 5) == 5

    def test_zero(self):
        assert lcm(0, 5) == 0

    def test_one(self):
        assert lcm(1, 7) == 7


class TestMean:
    def test_basic(self):
        assert mean([1, 2, 3, 4, 5]) == 3.0

    def test_single_element(self):
        assert mean([42]) == 42.0

    def test_floats(self):
        assert mean([1.5, 2.5, 3.5]) == 2.5

    def test_empty_raises(self):
        with pytest.raises(ValueError):
            mean([])


class TestMedian:
    def test_odd_count(self):
        assert median([1, 3, 5]) == 3

    def test_even_count(self):
        assert median([1, 2, 3, 4]) == 2.5

    def test_unsorted(self):
        assert median([5, 1, 3]) == 3

    def test_single_element(self):
        assert median([7]) == 7

    def test_empty_raises(self):
        with pytest.raises(ValueError):
            median([])


class TestStandardDeviation:
    def test_uniform(self):
        assert standard_deviation([5, 5, 5]) == 0.0

    def test_basic(self):
        result = standard_deviation([2, 4, 4, 4, 5, 5, 7, 9])
        assert abs(result - 2.0) < 0.01

    def test_empty_raises(self):
        with pytest.raises(ValueError):
            standard_deviation([])
