
# RAPORT – Liskov Substitution Principle (LSP)

## 1. Dalja para korrigjimit

Para korrigjimit, Card e zbatonte saktë kontratën,
ndërsa Voucher kishte dy shkelje.

Hyrjet problematike:

Voucher 1 true false SHKELJE
Voucher 99 true false SHKELJE

Shkelje në rastet e provuara 2

Student2 DECLINED vende 1 rezervime 0 SMS 0

Programi dështonte te kontrolli i kontratës së pagesës.

## 2. Shkaku i problemit

Në IPaymentPort, kontrata kërkon që çdo shumë
pozitive në centë të pranohet.

Implementimi i mëparshëm në Voucher ishte:

    public bool Charge(int cents) => cents >= 100;

Ky kusht refuzonte pagesat pozitive më të vogla
se 100 centë.

## 3. Korrigjimi

Në Voucher.cs u ndryshua kushti në:

    public bool Charge(int cents) => cents > 0;

Nuk u ndryshuan testet dhe as klasat e tjera.

## 4. Dalja pas korrigjimit

Student1 CONFIRMED Student2 FULL [9000]

Card 9000 True True OK
Card 1 True True OK
Card 99 True True OK
Card 100 True True OK
Card 0 False False OK
Card -1 False False OK

Voucher 9000 True True OK
Voucher 1 True True OK
Voucher 99 True True OK
Voucher 100 True True OK
Voucher 0 False False OK
Voucher -1 False False OK

Shkelje në rastet e provuara 0

Student2 CONFIRMED vende 0 rezervime 1 SMS 1

Të gjitha kontrollet përfundojnë me sukses.

## 5. Arsyetimi për LSP

Liskov Substitution Principle kërkon që një
implementim të mund të zëvendësojë një tjetër
pa prishur sjelljen e pritur nga programi.

Voucher dhe Card implementojnë IPaymentPort.

Për shkak se Voucher refuzonte pagesat pozitive
nën 100 centë, nuk e respektonte kontratën
e përbashkët.

Pas ndryshimit të kushtit, të dy implementimet
respektojnë të njëjtën kontratë.

## 6. Rast shtesë kufitar

U shqyrtua vlera int.MaxValue (2,147,483,647).

Kjo është vlera më e madhe pozitive e tipit int.

Rezultati i pritur:
Voucher.Charge(int.MaxValue) = true

Kushti cents > 0 e pranon këtë vlerë pa
probleme të overflow-it në llogaritjen e kushtit.
