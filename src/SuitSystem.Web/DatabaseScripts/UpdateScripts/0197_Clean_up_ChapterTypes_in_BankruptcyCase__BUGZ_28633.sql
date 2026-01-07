
update BankruptcyCase
set ChapterType = ltrim(rtrim(right(ChapterType, (Len(ChapterType) - Len('Chapter ')))))
where ChapterType like 'Chapter %'

