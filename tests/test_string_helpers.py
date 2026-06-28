"""Tests for string_helpers module."""

import pytest

from src.utils.string_helpers import (
    camel_to_snake,
    is_palindrome,
    reverse_words,
    slugify,
    snake_to_camel,
    strip_html_tags,
    truncate,
    word_count,
)


class TestSlugify:
    def test_basic(self):
        assert slugify("Hello World") == "hello-world"

    def test_special_characters(self):
        assert slugify("Hello, World! How's it?") == "hello-world-hows-it"

    def test_multiple_spaces(self):
        assert slugify("Hello   World") == "hello-world"

    def test_custom_separator(self):
        assert slugify("Hello World", separator="_") == "hello_world"

    def test_leading_trailing_spaces(self):
        assert slugify("  Hello World  ") == "hello-world"

    def test_empty_string(self):
        assert slugify("") == ""

    def test_already_slug(self):
        assert slugify("hello-world") == "hello-world"


class TestTruncate:
    def test_short_text(self):
        assert truncate("Hi", 10) == "Hi"

    def test_exact_length(self):
        assert truncate("Hello", 5) == "Hello"

    def test_truncation(self):
        assert truncate("Hello, World!", 10) == "Hello, ..."

    def test_custom_suffix(self):
        assert truncate("Hello, World!", 10, suffix="~") == "Hello, Wo~"

    def test_empty_string(self):
        assert truncate("", 5) == ""


class TestCamelToSnake:
    def test_camel_case(self):
        assert camel_to_snake("camelCase") == "camel_case"

    def test_pascal_case(self):
        assert camel_to_snake("PascalCase") == "pascal_case"

    def test_multiple_words(self):
        assert camel_to_snake("myVariableName") == "my_variable_name"

    def test_acronym(self):
        assert camel_to_snake("getHTTPResponse") == "get_http_response"

    def test_single_word(self):
        assert camel_to_snake("hello") == "hello"


class TestSnakeToCamel:
    def test_basic(self):
        assert snake_to_camel("hello_world") == "helloWorld"

    def test_pascal_mode(self):
        assert snake_to_camel("hello_world", pascal=True) == "HelloWorld"

    def test_single_word(self):
        assert snake_to_camel("hello") == "hello"

    def test_multiple_words(self):
        assert snake_to_camel("my_variable_name") == "myVariableName"


class TestStripHtmlTags:
    def test_basic(self):
        assert strip_html_tags("<p>Hello</p>") == "Hello"

    def test_nested(self):
        assert strip_html_tags("<div><p>Hello</p></div>") == "Hello"

    def test_no_tags(self):
        assert strip_html_tags("Hello World") == "Hello World"

    def test_attributes(self):
        assert strip_html_tags('<a href="url">Link</a>') == "Link"

    def test_empty(self):
        assert strip_html_tags("") == ""


class TestWordCount:
    def test_basic(self):
        assert word_count("Hello World") == 2

    def test_empty(self):
        assert word_count("") == 0

    def test_whitespace_only(self):
        assert word_count("   ") == 0

    def test_multiple_spaces(self):
        assert word_count("Hello   World   Test") == 3

    def test_single_word(self):
        assert word_count("Hello") == 1


class TestReverseWords:
    def test_basic(self):
        assert reverse_words("Hello World") == "World Hello"

    def test_single_word(self):
        assert reverse_words("Hello") == "Hello"

    def test_multiple_words(self):
        assert reverse_words("one two three") == "three two one"


class TestIsPalindrome:
    def test_simple_palindrome(self):
        assert is_palindrome("racecar") is True

    def test_not_palindrome(self):
        assert is_palindrome("hello") is False

    def test_case_insensitive(self):
        assert is_palindrome("Racecar") is True

    def test_with_spaces(self):
        assert is_palindrome("A man a plan a canal Panama") is True

    def test_with_punctuation(self):
        assert is_palindrome("Was it a car or a cat I saw?") is True

    def test_empty(self):
        assert is_palindrome("") is True
