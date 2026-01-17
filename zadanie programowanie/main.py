class Book:
    def __init__(self, title, author):
        self.title = title
        self.author = author
        self.is_available = True  # czy książka jest dostępna
    def display_info(self):
        print('Książka: "{}" ({}) - {}'.format(
            self.title,
            self.author,
            'dostępna' if self.is_available else 'wypożyczona'
        ))

class Member:
    def __init__(self, name, member_id):
        self.name = name
        self.member_id = member_id
    def display_info(self):
        print("Czytelnik: {}, ID: {}".format(self.name, self.member_id))

class Loan:
    def __init__(self, book, member, loan_date):
        self.book = book
        self.member = member
        self.loan_date = loan_date
        self.return_date = None
    def mark_returned(self, return_date):
        self.return_date = return_date
        self.book.is_available = True
    def display_info(self):
        status = "zwrócona" if self.return_date else "wypożyczona"
        print('Wypożyczenie: "{}" dla {}, data wypożyczenia: {}, status: {}'.format(
            self.book.title,
            self.member.name,
            self.loan_date,
            status
        ))

class Library:
    def __init__(self, name):
        self.name = name
        self.books = []
        self.members = []
        self.loans = []
    def add_book(self, book):
        self.books.append(book)
    def add_member(self, member):
        self.members.append(member)
    def loan_book(self, book, member):
        if not book.is_available:
            print('Książka "{}" jest już wypożyczona.'.format(book.title))
            return None
        book.is_available = False
        loan = Loan(book, member, date.today())
        self.loans.append(loan)
        print('Wypożyczono książkę "{}" czytelnikowi {}.'.format(
            book.title, member.name))
        return loan
    def return_book(self, loan):
        if loan.return_date is not None:
            print("To wypożyczenie zostało już wcześniej zwrócone.")
            return
        loan.mark_returned(date.today())
        print('Zwrócono książkę "{}" od {}.'.format(
            loan.book.title, loan.member.name))

if __name__ == "__main__":
    lib = Library("Biblioteka Miejska")
    book1 = Book("Pan Tadeusz", "Adam Mickiewicz")
    book2 = Book("Lalka", "Bolesław Prus")
    lib.add_book(book1)
    lib.add_book(book2)
    m1 = Member("Jan Kowalski", "M001")
    m2 = Member("Anna Nowak", "M002")
    lib.add_member(m1)
    lib.add_member(m2)
    print("=== Stan początkowy książek ===")
    book1.display_info()
    book2.display_info()
    print("\n=== Wypożyczenie ===")
    loan1 = lib.loan_book(book1, m1)
    print("\n=== Stan po wypożyczeniu ===")
    book1.display_info()
    book2.display_info()
    print("\n=== Ponowna próba wypożyczenia tej samej książki ===")
    lib.loan_book(book1, m2)
    print("\n=== Zwrot ===")
    if loan1 is not None:
        lib.return_book(loan1)
    print("\n=== Stan końcowy książek ===")
    book1.display_info()
    book2.display_info()
