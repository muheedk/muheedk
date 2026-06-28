"""Tests for validators module."""

import pytest

from src.utils.validators import (
    is_strong_password,
    is_valid_date,
    is_valid_email,
    is_valid_hex_color,
    is_valid_ipv4,
    is_valid_url,
)


class TestIsValidEmail:
    def test_valid_email(self):
        assert is_valid_email("user@example.com") is True

    def test_valid_with_plus(self):
        assert is_valid_email("user+tag@example.com") is True

    def test_valid_subdomain(self):
        assert is_valid_email("user@mail.example.com") is True

    def test_missing_at(self):
        assert is_valid_email("userexample.com") is False

    def test_missing_domain(self):
        assert is_valid_email("user@") is False

    def test_missing_tld(self):
        assert is_valid_email("user@example") is False

    def test_empty(self):
        assert is_valid_email("") is False

    def test_spaces(self):
        assert is_valid_email("user @example.com") is False


class TestIsValidUrl:
    def test_valid_http(self):
        assert is_valid_url("http://example.com") is True

    def test_valid_https(self):
        assert is_valid_url("https://example.com") is True

    def test_with_path(self):
        assert is_valid_url("https://example.com/path/to/page") is True

    def test_no_scheme(self):
        assert is_valid_url("example.com") is False

    def test_ftp_invalid(self):
        assert is_valid_url("ftp://example.com") is False

    def test_empty(self):
        assert is_valid_url("") is False


class TestIsValidIpv4:
    def test_valid(self):
        assert is_valid_ipv4("192.168.1.1") is True

    def test_all_zeros(self):
        assert is_valid_ipv4("0.0.0.0") is True

    def test_max_values(self):
        assert is_valid_ipv4("255.255.255.255") is True

    def test_out_of_range(self):
        assert is_valid_ipv4("256.1.1.1") is False

    def test_too_few_octets(self):
        assert is_valid_ipv4("192.168.1") is False

    def test_too_many_octets(self):
        assert is_valid_ipv4("192.168.1.1.1") is False

    def test_leading_zeros(self):
        assert is_valid_ipv4("01.01.01.01") is False

    def test_non_numeric(self):
        assert is_valid_ipv4("a.b.c.d") is False

    def test_empty(self):
        assert is_valid_ipv4("") is False


class TestIsStrongPassword:
    def test_strong(self):
        assert is_strong_password("Abc123!@#") is True

    def test_too_short(self):
        assert is_strong_password("Ab1!") is False

    def test_no_uppercase(self):
        assert is_strong_password("abc123!@#") is False

    def test_no_lowercase(self):
        assert is_strong_password("ABC123!@#") is False

    def test_no_digit(self):
        assert is_strong_password("Abcdefg!@") is False

    def test_no_special(self):
        assert is_strong_password("Abcdefg123") is False

    def test_empty(self):
        assert is_strong_password("") is False


class TestIsValidHexColor:
    def test_six_digit_with_hash(self):
        assert is_valid_hex_color("#ff0000") is True

    def test_three_digit_with_hash(self):
        assert is_valid_hex_color("#f00") is True

    def test_six_digit_no_hash(self):
        assert is_valid_hex_color("ff0000") is True

    def test_three_digit_no_hash(self):
        assert is_valid_hex_color("f00") is True

    def test_uppercase(self):
        assert is_valid_hex_color("#FF0000") is True

    def test_invalid_chars(self):
        assert is_valid_hex_color("#gg0000") is False

    def test_wrong_length(self):
        assert is_valid_hex_color("#ff00") is False

    def test_empty(self):
        assert is_valid_hex_color("") is False


class TestIsValidDate:
    def test_valid_date(self):
        assert is_valid_date("2024-01-15") is True

    def test_invalid_date(self):
        assert is_valid_date("2024-13-01") is False

    def test_invalid_format(self):
        assert is_valid_date("01/15/2024") is False

    def test_custom_format(self):
        assert is_valid_date("15/01/2024", fmt="%d/%m/%Y") is True

    def test_leap_year(self):
        assert is_valid_date("2024-02-29") is True

    def test_non_leap_year(self):
        assert is_valid_date("2023-02-29") is False

    def test_empty(self):
        assert is_valid_date("") is False
