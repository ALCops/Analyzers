pageextension 50101 MySetupCardExt extends MySetupCard
{
    trigger OnOpenPage()
    begin
        [|Rec.SetLoadFields(Description)|];
        Rec.Get();
        Message(Rec.Description);
    end;
}

page 50100 MySetupCard
{
    PageType = Card;
    SourceTable = MySetup;
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}