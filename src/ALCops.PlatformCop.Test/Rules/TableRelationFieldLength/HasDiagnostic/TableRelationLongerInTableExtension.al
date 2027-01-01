table 50100 "My Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50101 "My Other Table"
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

tableextension 50100 "My Extension" extends "My Table"
{
    fields
    {
        field(2; [|"My Qualified Field"|]; Code[10])
        {
            TableRelation = "My Other Table".MyField;
        }

        field(3; [|"My Primary Key Field"|]; Code[10])
        {
            TableRelation = "My Other Table";
        }
    }
}
