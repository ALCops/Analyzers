// The base page is declared in DependencyProject/ReferencedPagePrimaryKeyUnquotedRecSelf.al
pageextension 50100 MyPageExt extends MyPage
{
    layout
    {
        addlast(Lines)
        {
            [|field(Code; Rec.MyField) { }|]
        }
    }
}
