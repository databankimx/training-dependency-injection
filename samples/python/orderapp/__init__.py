"""The order application used throughout the dependency injection tutorial."""

from .adapters import CardPaymentGateway, ConsoleNotifier, FileOrderRepository, StockTableInventory, SystemClock
from .models import Order, OrderLine, PaymentResult, PlaceOrderResult
from .ports import Clock, Inventory, Notifier, OrderRepository, PaymentGateway
from .service import OrderService

__all__ = [
    "CardPaymentGateway",
    "Clock",
    "ConsoleNotifier",
    "FileOrderRepository",
    "Inventory",
    "Notifier",
    "Order",
    "OrderLine",
    "OrderRepository",
    "OrderService",
    "PaymentGateway",
    "PaymentResult",
    "PlaceOrderResult",
    "StockTableInventory",
    "SystemClock",
]
