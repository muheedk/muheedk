"""String manipulation utilities."""

__all__ = [
    "slugify",
    "truncate",
    "camel_to_snake",
    "snake_to_camel",
    "strip_html_tags",
    "word_count",
    "reverse_words",
    "is_palindrome",
]

import re


def slugify(text: str, separator: str = "-") -> str:
    """Convert text to a URL-friendly slug."""
    text = text.lower().strip()
    text = re.sub(r"[^\w\s-]", "", text)
    text = re.sub(r"[\s_-]+", separator, text)
    text = text.strip(separator)
    return text


def truncate(text: str, max_length: int, suffix: str = "...") -> str:
    """Truncate text to max_length, appending suffix if truncated."""
    if len(text) <= max_length:
        return text
    return text[: max_length - len(suffix)] + suffix


def camel_to_snake(name: str) -> str:
    """Convert camelCase or PascalCase to snake_case."""
    s1 = re.sub(r"(.)([A-Z][a-z]+)", r"\1_\2", name)
    return re.sub(r"([a-z0-9])([A-Z])", r"\1_\2", s1).lower()


def snake_to_camel(name: str, pascal: bool = False) -> str:
    """Convert snake_case to camelCase (or PascalCase if pascal=True)."""
    components = name.split("_")
    if pascal:
        return "".join(x.title() for x in components)
    return components[0] + "".join(x.title() for x in components[1:])


def strip_html_tags(html: str) -> str:
    """Remove HTML tags from a string."""
    return re.sub(r"<[^>]+>", "", html)


def word_count(text: str) -> int:
    """Count words in text."""
    return len(text.split()) if text.strip() else 0


def reverse_words(text: str) -> str:
    """Reverse the order of words in a string."""
    return " ".join(text.split()[::-1])


def is_palindrome(text: str) -> bool:
    """Check if text is a palindrome (ignoring case and non-alphanumeric)."""
    cleaned = re.sub(r"[^a-z0-9]", "", text.lower())
    return cleaned == cleaned[::-1]
